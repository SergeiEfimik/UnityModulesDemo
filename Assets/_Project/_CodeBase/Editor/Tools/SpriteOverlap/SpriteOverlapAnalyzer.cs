using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace CodeBase.Editor.Tools.SpriteOverlap
{
    /// <summary>
    /// CPU pixel-overlap analyzer. Sprite meshes are projected through the map camera view,
    /// rasterized on a grid around the target sprite and sampled against the sprite texture alpha.
    /// Nothing is rendered, so Terrain, other renderers, post-processing and URP don't affect the result.
    /// </summary>
    public sealed partial class SpriteOverlapAnalyzer : IDisposable
    {
        private const int CoverageJobBatchSize = 64;
        private const int ParallelCombineWorkThreshold = 4096;
        private const long MaximumCachedAlphaMapBytes = 128L * 1024 * 1024;

        [AutoStaticsCleanup]
        private static readonly Comparison<SpriteInfo> CandidateMinXComparer = CompareCandidateMinX;

        [AutoStaticsCleanup]
        private static readonly Comparison<SpriteInfo> CandidateOrderComparer = CompareCandidateOrder;

        [AutoStaticsCleanup]
        private static readonly Dictionary<AlphaMapCacheKey, CachedAlphaMap> AlphaMapCache = new();

        [AutoStaticsCleanup]
        private static long _cachedAlphaMapBytes;

        [AutoStaticsCleanup]
        private static long _alphaMapAccessCounter;

        [AutoStaticsCleanup]
        private static int _activeAnalyzers;

        private readonly Camera _camera;
        private readonly Matrix4x4 _worldToCamera;
        private readonly Vector3 _cameraPosition;
        private readonly TransparencySortMode _sortMode;
        private readonly int _resolution;
        private readonly byte _alphaCutoff;

        private readonly Dictionary<SpriteRenderer, SpriteInfo> _infos = new();
        private readonly List<SpriteInfo> _candidates = new();
        private readonly List<SpriteInfo> _candidatesByMinX = new();
        private readonly List<SpriteInfo> _rasterCandidates = new();
        private readonly List<OccluderHit> _lastOccluderHits = new();

        private NativeArray<byte>[] _rasterMasks = Array.Empty<NativeArray<byte>>();

        private NativeArray<byte> _targetMask;
        private NativeArray<byte> _coveredMask;
        private NativeArray<byte> _occluderMask;
        private NativeArray<byte> _combinedRasterMasks;
        private NativeArray<int> _occluderHitCounts;
        private NativeArray<int> _coveredPixelCounts;
        private SpriteInfo _lastAnalyzedTarget;
        private Transform _lastAnalyzedOwnerRoot;
        private bool _disposed;

        static SpriteOverlapAnalyzer()
        {
            AssemblyReloadEvents.beforeAssemblyReload += ClearAlphaMapCache;
            EditorApplication.quitting += ClearAlphaMapCache;
        }

        public SpriteOverlapAnalyzer(
            Camera camera,
            IEnumerable<SpriteRenderer> sceneRenderers,
            int resolution,
            float alphaCutoff)
        {
            _camera = camera;
            _worldToCamera = camera.worldToCameraMatrix;
            _cameraPosition = camera.transform.position;
            _sortMode = ResolveSortMode(camera);
            _resolution = Mathf.Max(8, resolution);
            _alphaCutoff = (byte)Mathf.Clamp(Mathf.RoundToInt(alphaCutoff * 255f), 1, 255);

            foreach (var renderer in sceneRenderers)
            {
                var info = GetInfo(renderer);

                if (info == null)
                    continue;

                info.CandidateOrder = _candidates.Count;
                _candidates.Add(info);
                _candidatesByMinX.Add(info);
            }

            _candidatesByMinX.Sort(CandidateMinXComparer);
            _activeAnalyzers++;
        }

        public OverlapAnalysisResult Analyze(SpriteRenderer target, Transform ownerRoot)
        {
            _lastAnalyzedTarget = null;
            _lastAnalyzedOwnerRoot = null;
            _lastOccluderHits.Clear();

            var targetInfo = GetInfo(target);

            if (targetInfo == null)
                return default;

            var grid = BuildGrid(targetInfo);

            if (grid.Count == 0)
                return default;

            EnsureMaskCapacity(grid.MaskCount);
            Rasterize(targetInfo, grid, _targetMask, false);

            int visiblePixels = CountTrues(_targetMask, grid.MaskCount);

            if (visiblePixels == 0)
                return default;

            int bestHits = 0;
            GameObject primaryOccluder = null;

            CollectOccluders(targetInfo, ownerRoot);

            RasterizeOccluders(grid);

            int coveredPixels = CombineOccluderMasks(grid);

            for (int candidateIndex = 0; candidateIndex < _rasterCandidates.Count; candidateIndex++)
            {
                var occluder = _rasterCandidates[candidateIndex];
                int hits = _occluderHitCounts[candidateIndex];

                if (hits > 0)
                    _lastOccluderHits.Add(new OccluderHit(occluder, hits));

                if (hits <= bestHits)
                    continue;

                bestHits = hits;
                primaryOccluder = occluder.Renderer.gameObject;
            }

            _lastAnalyzedTarget = targetInfo;
            _lastAnalyzedOwnerRoot = ownerRoot;

            return new OverlapAnalysisResult
            {
                OverlapPercentage = (float)coveredPixels / visiblePixels,
                PrimaryOccluder = primaryOccluder
            };
        }

        public ImmutableArray<ObjectOccluderInfo> AnalyzeObject(SpriteRenderer target, Transform ownerRoot)
        {
            var targetInfo = GetInfo(target);

            if (targetInfo == null)
                return new ImmutableArray<ObjectOccluderInfo>();

            var result = new List<ObjectOccluderInfo>();

            if (ReferenceEquals(_lastAnalyzedTarget, targetInfo) && _lastAnalyzedOwnerRoot == ownerRoot)
            {
                foreach (var hit in _lastOccluderHits)
                    AddObjectOccluderInfo(result, hit.Occluder, hit.PixelCount);

                return result.ToImmutableArray();
            }

            var grid = BuildGrid(targetInfo);

            if (grid.Count == 0)
                return ImmutableArray<ObjectOccluderInfo>.Empty;

            EnsureMaskCapacity(grid.MaskCount);
            Rasterize(targetInfo, grid, _targetMask, false);

            CollectOccluders(targetInfo, ownerRoot);
            RasterizeOccluders(grid);

            CountOccluderHits(grid);

            for (int candidateIndex = 0; candidateIndex < _rasterCandidates.Count; candidateIndex++)
            {
                var occluder = _rasterCandidates[candidateIndex];
                int occluderPixelsOnObject = _occluderHitCounts[candidateIndex];

                if (occluderPixelsOnObject > 0)
                    AddObjectOccluderInfo(result, occluder, occluderPixelsOnObject);
            }

            return result.ToImmutableArray();
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true;

            foreach (var info in _infos.Values)
                info.Dispose();

            _infos.Clear();
            _candidates.Clear();
            _candidatesByMinX.Clear();
            _rasterCandidates.Clear();
            _lastOccluderHits.Clear();
            DisposeIfCreated(ref _targetMask);
            DisposeIfCreated(ref _coveredMask);
            DisposeIfCreated(ref _occluderMask);
            DisposeIfCreated(ref _combinedRasterMasks);
            DisposeIfCreated(ref _occluderHitCounts);
            DisposeIfCreated(ref _coveredPixelCounts);

            for (int i = 0; i < _rasterMasks.Length; i++)
                DisposeIfCreated(ref _rasterMasks[i]);

            _lastAnalyzedTarget = null;
            _lastAnalyzedOwnerRoot = null;

            _activeAnalyzers--;

            if (_activeAnalyzers == 0)
                PruneAlphaMapCache();
        }

        private SpriteInfo GetInfo(SpriteRenderer renderer)
        {
            if (!renderer)
                return null;

            if (_infos.TryGetValue(renderer, out var cached))
                return cached;

            var info = BuildInfo(renderer);

            if (info != null)
                _infos[renderer] = info;

            return info;
        }

        private SpriteInfo BuildInfo(SpriteRenderer renderer)
        {
            if (!renderer.enabled || !renderer.gameObject.activeInHierarchy)
                return null;

            var sprite = renderer.sprite;

            if (!sprite || !sprite.texture)
                return null;

            var vertices = sprite.vertices;
            var localToWorld = renderer.transform.localToWorldMatrix;
            float flipX = renderer.flipX ? -1f : 1f;
            float flipY = renderer.flipY ? -1f : 1f;

            var uvs = sprite.uv;
            var triangles = sprite.triangles;
            var geometry = new NativeArray<float2>(
                vertices.Length + uvs.Length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
            NativeArray<ushort> nativeTriangles = default;
            var min = new Vector2(float.MaxValue, float.MaxValue);
            var max = new Vector2(float.MinValue, float.MinValue);

            try
            {
                nativeTriangles = new NativeArray<ushort>(triangles, Allocator.Persistent);

                for (int i = 0; i < vertices.Length; i++)
                {
                    var local = new Vector3(vertices[i].x * flipX, vertices[i].y * flipY, 0f);
                    var world = localToWorld.MultiplyPoint3x4(local);

                    if (!TryProject(world, out var point))
                        return null;

                    geometry[i] = new float2(point.x, point.y);
                    min = Vector2.Min(min, point);
                    max = Vector2.Max(max, point);
                }

                for (int i = 0; i < uvs.Length; i++)
                    geometry[vertices.Length + i] = new float2(uvs[i].x, uvs[i].y);

                var sortingGroup = renderer.GetComponentInParent<SortingGroup>();
                bool useGroup = sortingGroup && sortingGroup.enabled;

                int layerId = useGroup ? sortingGroup.sortingLayerID : renderer.sortingLayerID;
                int order = useGroup ? sortingGroup.sortingOrder : renderer.sortingOrder;
                var sortPoint = useGroup
                    ? sortingGroup.transform.position
                    : renderer.spriteSortPoint == SpriteSortPoint.Pivot
                        ? renderer.transform.position
                        : renderer.bounds.center;

                var info = new SpriteInfo(
                    renderer, geometry, nativeTriangles, vertices.Length,
                    sprite.texture,
                    Rect.MinMaxRect(min.x, min.y, max.x, max.y),
                    SortingLayer.GetLayerValueFromID(layerId), order,
                    GetSortDepth(sortPoint));
                geometry = default;
                nativeTriangles = default;
                return info;
            }
            finally
            {
                if (geometry.IsCreated)
                    geometry.Dispose();

                if (nativeTriangles.IsCreated)
                    nativeTriangles.Dispose();
            }
        }

        private Grid BuildGrid(SpriteInfo info)
        {
            var rect = info.ScreenRect;
            float cell = Mathf.Max(rect.width, rect.height) / _resolution;

            if (cell <= 0f)
                return default;

            int width = Mathf.Max(1, Mathf.CeilToInt(rect.width / cell));
            int height = Mathf.Max(1, Mathf.CeilToInt(rect.height / cell));
            return new Grid(rect.min, cell, width, height);
        }

        private void AddObjectOccluderInfo(
            List<ObjectOccluderInfo> result,
            SpriteInfo occluder,
            int occluderPixelsOnObject)
        {
            int occluderTotalPixels = RasterizeAndCount(occluder);
            float occluderCoverPercentage = occluderTotalPixels > 0
                ? (float)occluderPixelsOnObject / occluderTotalPixels
                : 0f;

            result.Add(new ObjectOccluderInfo
            {
                Occluder = occluder.Renderer.gameObject,
                OccluderCoverPercentage = occluderCoverPercentage
            });
        }

        private static bool CanOcclude(SpriteInfo occluder, SpriteInfo targetInfo, Transform ownerRoot)
        {
            if (occluder == targetInfo)
                return false;

            if (!occluder.ScreenRect.Overlaps(targetInfo.ScreenRect) || !IsInFront(occluder, targetInfo))
                return false;

            return !ownerRoot || !occluder.Renderer.transform.IsChildOf(ownerRoot);
        }

        private void EnsureMaskCapacity(int count)
        {
            EnsureMaskCapacity(ref _targetMask, count);
            EnsureMaskCapacity(ref _coveredMask, count);
            EnsureMaskCapacity(ref _occluderMask, count);
        }

        private static void EnsureMaskCapacity(ref NativeArray<byte> mask, int count)
        {
            if (mask.IsCreated && mask.Length >= count)
                return;

            DisposeIfCreated(ref mask);
            mask = new NativeArray<byte>(count, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
        }

        private static void EnsureMaskCapacity(ref NativeArray<int> mask, int count)
        {
            if (mask.IsCreated && mask.Length >= count)
                return;

            DisposeIfCreated(ref mask);
            mask = new NativeArray<int>(count, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
        }

        private void EnsureRasterMaskCapacity(int count, int maskCount)
        {
            if (_rasterMasks.Length < count)
                Array.Resize(ref _rasterMasks, count);

            for (int i = 0; i < count; i++)
                EnsureMaskCapacity(ref _rasterMasks[i], maskCount);
        }

        private static void DisposeIfCreated(ref NativeArray<byte> array)
        {
            if (!array.IsCreated)
                return;

            array.Dispose();
            array = default;
        }

        private static void DisposeIfCreated(ref NativeArray<int> array)
        {
            if (!array.IsCreated)
                return;

            array.Dispose();
            array = default;
        }

        private static void ClearMask(NativeArray<byte> mask, int count)
        {
            for (int i = 0; i < count; i++)
                mask[i] = 0;
        }

        private int RasterizeAndCount(SpriteInfo info)
        {
            if (info.HasSampledPixelCount)
                return info.SampledPixelCount;

            var grid = BuildGrid(info);

            if (grid.Count == 0)
            {
                info.SampledPixelCount = 0;
                info.HasSampledPixelCount = true;
                return 0;
            }

            EnsureMaskCapacity(grid.MaskCount);
            Rasterize(info, grid, _occluderMask, false);
            info.SampledPixelCount = CountTrues(_occluderMask, grid.MaskCount);
            info.HasSampledPixelCount = true;
            return info.SampledPixelCount;
        }

        private static int CountTrues(NativeArray<byte> mask, int count)
        {
            int total = 0;

            for (int i = 0; i < count; i++)
                total += (int)math.countbits((uint)mask[i]);

            return total;
        }

        private bool TryProject(Vector3 world, out Vector2 point)
        {
            var view = _worldToCamera.MultiplyPoint3x4(world);
            float depth = -view.z;

            if (_camera.orthographic)
            {
                point = new Vector2(view.x, view.y);
                return true;
            }

            if (depth <= 0.0001f)
            {
                point = default;
                return false;
            }

            point = new Vector2(view.x / depth, view.y / depth);
            return true;
        }

        private static bool IsInFront(SpriteInfo occluder, SpriteInfo target)
        {
            if (occluder.LayerValue != target.LayerValue)
                return occluder.LayerValue > target.LayerValue;

            if (occluder.Order != target.Order)
                return occluder.Order > target.Order;

            return occluder.Depth < target.Depth - 1e-5f;
        }

        private static TransparencySortMode ResolveSortMode(Camera camera)
        {
            var mode = camera.transparencySortMode;

            if (mode == TransparencySortMode.Default)
                mode = GraphicsSettings.transparencySortMode;

            if (mode == TransparencySortMode.Default)
                mode = camera.orthographic ? TransparencySortMode.Orthographic : TransparencySortMode.Perspective;

            return mode;
        }

        private float GetSortDepth(Vector3 position)
        {
            return _sortMode switch
            {
                TransparencySortMode.Orthographic =>
                    -_worldToCamera.MultiplyPoint3x4(position).z,
                TransparencySortMode.CustomAxis =>
                    Vector3.Dot(position, GraphicsSettings.transparencySortAxis),
                _ => (position - _cameraPosition).sqrMagnitude
            };
        }

        private void CollectOccluders(SpriteInfo targetInfo, Transform ownerRoot)
        {
            _rasterCandidates.Clear();
            var targetRect = targetInfo.ScreenRect;
            int candidateLimit = FindCandidateLimit(targetRect.xMax);

            if (candidateLimit >= _candidates.Count * 3 / 4)
            {
                foreach (var candidate in _candidates)
                {
                    if (CanOcclude(candidate, targetInfo, ownerRoot))
                        _rasterCandidates.Add(candidate);
                }

                return;
            }

            for (int i = 0; i < candidateLimit; i++)
            {
                var candidate = _candidatesByMinX[i];

                if (candidate.ScreenRect.xMax < targetRect.xMin)
                    continue;

                if (CanOcclude(candidate, targetInfo, ownerRoot))
                    _rasterCandidates.Add(candidate);
            }

            _rasterCandidates.Sort(CandidateOrderComparer);
        }

        private int FindCandidateLimit(float maxX)
        {
            int low = 0;
            int high = _candidatesByMinX.Count;

            while (low < high)
            {
                int middle = low + ((high - low) >> 1);

                if (_candidatesByMinX[middle].ScreenRect.xMin <= maxX)
                    low = middle + 1;
                else
                    high = middle;
            }

            return low;
        }

        private static int CompareCandidateMinX(SpriteInfo first, SpriteInfo second)
        {
            int comparison = first.ScreenRect.xMin.CompareTo(second.ScreenRect.xMin);
            return comparison != 0 ? comparison : CompareCandidateOrder(first, second);
        }

        private static int CompareCandidateOrder(SpriteInfo first, SpriteInfo second)
        {
            return first.CandidateOrder.CompareTo(second.CandidateOrder);
        }

        private void RasterizeOccluders(Grid grid)
        {
            int count = _rasterCandidates.Count;

            if (count == 0)
                return;

            EnsureRasterMaskCapacity(count, grid.MaskCount);
            JobHandle combinedHandle = default;

            try
            {
                for (int i = 0; i < count; i++)
                {
                    var info = _rasterCandidates[i];
                    var job = CreateRasterizeJob(info, grid, _rasterMasks[i], true);
                    var handle = job.Schedule(grid.Height, 4);
                    combinedHandle = JobHandle.CombineDependencies(combinedHandle, handle);
                }
            }
            finally
            {
                combinedHandle.Complete();
            }
        }

        private int CombineOccluderMasks(Grid grid)
        {
            int candidateCount = _rasterCandidates.Count;

            if (candidateCount == 0)
                return 0;

            EnsureMaskCapacity(ref _occluderHitCounts, candidateCount);

            if ((long)candidateCount * grid.MaskCount < ParallelCombineWorkThreshold)
                return CombineOccluderMasksSerial(grid, candidateCount);

            PrepareCombinedMasks(grid, candidateCount);
            int coveredBatchCount = (grid.MaskCount + CoverageJobBatchSize - 1) / CoverageJobBatchSize;
            EnsureMaskCapacity(ref _coveredPixelCounts, coveredBatchCount);

            var hitJob = new SpriteOverlapCountOccluderHitsJob
            {
                TargetMask = _targetMask,
                OccluderMasks = _combinedRasterMasks,
                HitCounts = _occluderHitCounts,
                MaskCount = grid.MaskCount
            };
            var coverageJob = new SpriteOverlapCountCoveredPixelsJob
            {
                TargetMask = _targetMask,
                OccluderMasks = _combinedRasterMasks,
                CoveredPixelCounts = _coveredPixelCounts,
                MaskCount = grid.MaskCount,
                CandidateCount = candidateCount,
                BytesPerBatch = CoverageJobBatchSize
            };

            JobHandle hitHandle = hitJob.Schedule(candidateCount, 1);
            JobHandle coverageHandle = coverageJob.Schedule(coveredBatchCount, 1);
            JobHandle.CombineDependencies(hitHandle, coverageHandle).Complete();

            int coveredPixels = 0;

            for (int i = 0; i < coveredBatchCount; i++)
                coveredPixels += _coveredPixelCounts[i];

            return coveredPixels;
        }

        private int CombineOccluderMasksSerial(Grid grid, int candidateCount)
        {
            ClearMask(_coveredMask, grid.MaskCount);
            int coveredPixels = 0;

            for (int candidateIndex = 0; candidateIndex < candidateCount; candidateIndex++)
            {
                var occluderMask = _rasterMasks[candidateIndex];
                int hits = 0;

                for (int i = 0; i < grid.MaskCount; i++)
                {
                    byte overlap = (byte)(_targetMask[i] & occluderMask[i]);
                    hits += (int)math.countbits((uint)overlap);
                    byte newlyCovered = (byte)(overlap & ~_coveredMask[i]);
                    coveredPixels += (int)math.countbits((uint)newlyCovered);
                    _coveredMask[i] |= overlap;
                }

                _occluderHitCounts[candidateIndex] = hits;
            }

            return coveredPixels;
        }

        private void CountOccluderHits(Grid grid)
        {
            int candidateCount = _rasterCandidates.Count;

            if (candidateCount == 0)
                return;

            EnsureMaskCapacity(ref _occluderHitCounts, candidateCount);

            if ((long)candidateCount * grid.MaskCount < ParallelCombineWorkThreshold)
            {
                for (int candidateIndex = 0; candidateIndex < candidateCount; candidateIndex++)
                {
                    int hits = 0;
                    var mask = _rasterMasks[candidateIndex];

                    for (int i = 0; i < grid.MaskCount; i++)
                        hits += (int)math.countbits((uint)(_targetMask[i] & mask[i]));

                    _occluderHitCounts[candidateIndex] = hits;
                }

                return;
            }

            PrepareCombinedMasks(grid, candidateCount);
            ScheduleOccluderHitCountJob(grid, candidateCount).Complete();
        }

        private void PrepareCombinedMasks(Grid grid, int candidateCount)
        {
            int requiredLength = candidateCount * grid.MaskCount;
            EnsureMaskCapacity(ref _combinedRasterMasks, requiredLength);
            EnsureMaskCapacity(ref _occluderHitCounts, candidateCount);

            for (int candidateIndex = 0; candidateIndex < candidateCount; candidateIndex++)
            {
                NativeArray<byte>.Copy(
                    _rasterMasks[candidateIndex], 0,
                    _combinedRasterMasks, candidateIndex * grid.MaskCount,
                    grid.MaskCount);
            }
        }

        private JobHandle ScheduleOccluderHitCountJob(Grid grid, int candidateCount)
        {
            var job = new SpriteOverlapCountOccluderHitsJob
            {
                TargetMask = _targetMask,
                OccluderMasks = _combinedRasterMasks,
                HitCounts = _occluderHitCounts,
                MaskCount = grid.MaskCount
            };

            return job.Schedule(candidateCount, 1);
        }

        private void Rasterize(SpriteInfo info, Grid grid, NativeArray<byte> output, bool useTargetMask)
        {
            var job = CreateRasterizeJob(info, grid, output, useTargetMask);
            job.Schedule(grid.Height, 4).Complete();
        }

        private SpriteOverlapRasterizeJob CreateRasterizeJob(
            SpriteInfo info,
            Grid grid,
            NativeArray<byte> output,
            bool useTargetMask)
        {
            var alpha = info.Alpha ?? (info.Alpha = GetAlphaMap(info.Texture));

            return new SpriteOverlapRasterizeJob
            {
                Geometry = info.Geometry,
                Triangles = info.Triangles,
                OpaquePixels = alpha.OpaquePixels,
                RequiredMask = useTargetMask ? _targetMask : _coveredMask,
                Output = output,
                VertexCount = info.VertexCount,
                AlphaWidth = alpha.Width,
                AlphaHeight = alpha.Height,
                GridWidth = grid.Width,
                MaskStride = grid.MaskStride,
                GridOrigin = new float2(grid.Origin.x, grid.Origin.y),
                GridCell = grid.Cell,
                UseRequiredMask = useTargetMask
            };
        }

        private AlphaMap GetAlphaMap(Texture2D texture)
        {
            uint updateCount = texture.updateCount;
            var key = new AlphaMapCacheKey(texture.GetEntityId(), _alphaCutoff, updateCount);

            if (AlphaMapCache.TryGetValue(key, out var cached))
            {
                if (cached.Texture.TryGetTarget(out var cachedTexture) &&
                    cachedTexture && cachedTexture == texture &&
                    cached.UpdateCount == updateCount)
                {
                    cached.LastAccess = ++_alphaMapAccessCounter;
                    return cached.Map;
                }

                RemoveAlphaMapCacheEntry(key, cached);
            }

            var map = texture.isReadable
                ? CreateAlphaMap(texture, _alphaCutoff)
                : ReadPixelsViaRenderTexture(texture, _alphaCutoff);
            AlphaMapCache[key] = new CachedAlphaMap(texture, updateCount, map, ++_alphaMapAccessCounter);
            _cachedAlphaMapBytes += map.OpaquePixels.Length;
            return map;
        }

        private static void PruneAlphaMapCache()
        {
            while (_cachedAlphaMapBytes > MaximumCachedAlphaMapBytes && AlphaMapCache.Count > 0)
            {
                AlphaMapCacheKey leastRecentlyUsedKey = default;
                CachedAlphaMap leastRecentlyUsed = null;

                foreach (var entry in AlphaMapCache)
                {
                    if (leastRecentlyUsed != null && entry.Value.LastAccess >= leastRecentlyUsed.LastAccess)
                        continue;

                    leastRecentlyUsedKey = entry.Key;
                    leastRecentlyUsed = entry.Value;
                }

                if (leastRecentlyUsed == null)
                    break;

                RemoveAlphaMapCacheEntry(leastRecentlyUsedKey, leastRecentlyUsed);
            }
        }

        private static void RemoveAlphaMapCacheEntry(AlphaMapCacheKey key, CachedAlphaMap cached)
        {
            AlphaMapCache.Remove(key);
            _cachedAlphaMapBytes -= cached.Map.OpaquePixels.Length;
            cached.Map.Dispose();
        }

        private static void ClearAlphaMapCache()
        {
            foreach (var cached in AlphaMapCache.Values)
                cached.Map.Dispose();

            AlphaMapCache.Clear();
            _cachedAlphaMapBytes = 0;
        }

        private static AlphaMap ReadPixelsViaRenderTexture(Texture2D texture, byte alphaCutoff)
        {
            var previous = RenderTexture.active;
            var renderTexture = RenderTexture.GetTemporary(
                texture.width, texture.height, 0,
                RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
            Texture2D copy = null;

            try
            {
                Graphics.Blit(texture, renderTexture);
                RenderTexture.active = renderTexture;

                copy = new Texture2D(texture.width, texture.height, TextureFormat.RGBA32, false, true);
                copy.ReadPixels(new Rect(0, 0, texture.width, texture.height), 0, 0);
                return CreateAlphaMap(copy, alphaCutoff);
            }
            finally
            {
                if (copy)
                    Object.DestroyImmediate(copy);

                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(renderTexture);
            }
        }

        private static AlphaMap CreateAlphaMap(Texture2D texture, byte alphaCutoff)
        {
            if (texture.format == TextureFormat.RGBA32)
                return CreateAlphaMap(texture.GetPixelData<Color32>(0), texture.width, texture.height, alphaCutoff);

            return CreateAlphaMap(texture.GetPixels32(0), texture.width, texture.height, alphaCutoff);
        }

        private static AlphaMap CreateAlphaMap(
            NativeArray<Color32> pixels,
            int width,
            int height,
            byte alphaCutoff)
        {
            var opaquePixels = new NativeArray<byte>(
                (pixels.Length + 7) >> 3, Allocator.Persistent, NativeArrayOptions.ClearMemory);

            for (int i = 0; i < pixels.Length; i++)
            {
                if (pixels[i].a >= alphaCutoff)
                    opaquePixels[i >> 3] |= (byte)(1 << (i & 7));
            }

            return new AlphaMap(opaquePixels, width, height);
        }

        private static AlphaMap CreateAlphaMap(Color32[] pixels, int width, int height, byte alphaCutoff)
        {
            var opaquePixels = new NativeArray<byte>(
                (pixels.Length + 7) >> 3, Allocator.Persistent, NativeArrayOptions.ClearMemory);

            for (int i = 0; i < pixels.Length; i++)
            {
                if (pixels[i].a >= alphaCutoff)
                    opaquePixels[i >> 3] |= (byte)(1 << (i & 7));
            }

            return new AlphaMap(opaquePixels, width, height);
        }

        private struct Grid
        {
            public readonly Vector2 Origin;
            public readonly float Cell;
            public readonly int Width;
            public readonly int Height;
            public readonly int Count;
            public readonly int MaskStride;
            public readonly int MaskCount;

            public Grid(Vector2 origin, float cell, int width, int height)
            {
                Origin = origin;
                Cell = cell;
                Width = width;
                Height = height;
                Count = width * height;
                MaskStride = (width + 7) >> 3;
                MaskCount = MaskStride * height;
            }
        }

        private sealed class AlphaMap
        {
            public NativeArray<byte> OpaquePixels;
            public readonly int Width;
            public readonly int Height;

            public AlphaMap(NativeArray<byte> opaquePixels, int width, int height)
            {
                OpaquePixels = opaquePixels;
                Width = width;
                Height = height;
            }

            public void Dispose()
            {
                if (OpaquePixels.IsCreated)
                    OpaquePixels.Dispose();

                OpaquePixels = default;
            }
        }

        private readonly struct AlphaMapCacheKey : IEquatable<AlphaMapCacheKey>
        {
            private readonly EntityId _textureEntityId;
            private readonly byte _alphaCutoff;
            private readonly uint _updateCount;

            public AlphaMapCacheKey(EntityId textureEntityId, byte alphaCutoff, uint updateCount)
            {
                _textureEntityId = textureEntityId;
                _alphaCutoff = alphaCutoff;
                _updateCount = updateCount;
            }

            public bool Equals(AlphaMapCacheKey other)
            {
                return _textureEntityId.Equals(other._textureEntityId) &&
                       _alphaCutoff == other._alphaCutoff &&
                       _updateCount == other._updateCount;
            }

            public override bool Equals(object obj)
            {
                return obj is AlphaMapCacheKey other && Equals(other);
            }

            public override int GetHashCode()
            {
                unchecked
                {
                    return ((_textureEntityId.GetHashCode() * 397) ^ _alphaCutoff) * 397 ^ (int)_updateCount;
                }
            }
        }

        private sealed class CachedAlphaMap
        {
            public readonly WeakReference<Texture2D> Texture;
            public readonly uint UpdateCount;
            public readonly AlphaMap Map;
            public long LastAccess;

            public CachedAlphaMap(Texture2D texture, uint updateCount, AlphaMap map, long lastAccess)
            {
                Texture = new WeakReference<Texture2D>(texture);
                UpdateCount = updateCount;
                Map = map;
                LastAccess = lastAccess;
            }
        }

        private sealed class SpriteInfo
        {
            public readonly SpriteRenderer Renderer;
            public NativeArray<float2> Geometry;
            public NativeArray<ushort> Triangles;
            public readonly int VertexCount;
            public readonly Texture2D Texture;
            public AlphaMap Alpha;
            public readonly Rect ScreenRect;
            public readonly int LayerValue;
            public readonly int Order;
            public readonly float Depth;
            public bool HasSampledPixelCount;
            public int SampledPixelCount;
            public int CandidateOrder;

            public SpriteInfo(
                SpriteRenderer renderer,
                NativeArray<float2> geometry,
                NativeArray<ushort> triangles,
                int vertexCount,
                Texture2D texture,
                Rect screenRect,
                int layerValue,
                int order,
                float depth)
            {
                Renderer = renderer;
                Geometry = geometry;
                Triangles = triangles;
                VertexCount = vertexCount;
                Texture = texture;
                ScreenRect = screenRect;
                LayerValue = layerValue;
                Order = order;
                Depth = depth;
            }

            public void Dispose()
            {
                if (Geometry.IsCreated)
                    Geometry.Dispose();

                if (Triangles.IsCreated)
                    Triangles.Dispose();

                Geometry = default;
                Triangles = default;
            }
        }

        private readonly struct OccluderHit
        {
            public readonly SpriteInfo Occluder;
            public readonly int PixelCount;

            public OccluderHit(SpriteInfo occluder, int pixelCount)
            {
                Occluder = occluder;
                PixelCount = pixelCount;
            }
        }
    }
}