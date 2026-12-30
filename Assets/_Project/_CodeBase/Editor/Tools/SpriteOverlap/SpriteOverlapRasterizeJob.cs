using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace CodeBase.Editor.Tools.SpriteOverlap
{
    [BurstCompile(FloatMode = FloatMode.Strict)]
    internal struct SpriteOverlapRasterizeJob : IJobParallelFor
    {
        private const float EdgeEpsilon = -1e-5f;

        [ReadOnly] public NativeArray<float2> Geometry;
        [ReadOnly] public NativeArray<ushort> Triangles;
        [ReadOnly] public NativeArray<byte> OpaquePixels;
        [ReadOnly] public NativeArray<byte> RequiredMask;

        [NativeDisableParallelForRestriction]
        public NativeArray<byte> Output;

        public int VertexCount;
        public int AlphaWidth;
        public int AlphaHeight;
        public int GridWidth;
        public int MaskStride;
        public float2 GridOrigin;
        public float GridCell;
        public bool UseRequiredMask;

        public void Execute(int y)
        {
            int rowMaskStart = y * MaskStride;

            for (int i = 0; i < MaskStride; i++)
                Output[rowMaskStart + i] = 0;

            for (int t = 0; t + 2 < Triangles.Length; t += 3)
            {
                int ia = Triangles[t];
                int ib = Triangles[t + 1];
                int ic = Triangles[t + 2];

                var a = (Geometry[ia] - GridOrigin) / GridCell;
                var b = (Geometry[ib] - GridOrigin) / GridCell;
                var c = (Geometry[ic] - GridOrigin) / GridCell;

                float area = Edge(a, b, c);

                if (math.abs(area) < 1e-8f)
                    continue;

                int minX = math.max(0, (int)math.floor(math.min(a.x, math.min(b.x, c.x))));
                int maxX = math.min(GridWidth - 1, (int)math.ceil(math.max(a.x, math.max(b.x, c.x))));
                int minY = math.max(0, (int)math.floor(math.min(a.y, math.min(b.y, c.y))));
                int maxY = (int)math.ceil(math.max(a.y, math.max(b.y, c.y)));

                if (y < minY || y > maxY)
                    continue;

                float inverseArea = 1f / area;
                float w0Dx = (b.y - c.y) * inverseArea;
                float w0Dy = (c.x - b.x) * inverseArea;
                float w1Dx = (c.y - a.y) * inverseArea;
                float w1Dy = (a.x - c.x) * inverseArea;
                float w2Dx = -w0Dx - w1Dx;
                float w2Dy = -w0Dy - w1Dy;

                var firstSample = new float2(minX + 0.5f, minY + 0.5f);
                float w0Base = Edge(b, c, firstSample) * inverseArea;
                float w1Base = Edge(c, a, firstSample) * inverseArea;
                var uvA = Geometry[VertexCount + ia];
                var uvB = Geometry[VertexCount + ib];
                var uvC = Geometry[VertexCount + ic];
                var uvBase = uvA * w0Base + uvB * w1Base + uvC * (1f - w0Base - w1Base);
                var uvStepX = uvA * w0Dx + uvB * w1Dx + uvC * w2Dx;
                var uvStepY = uvA * w0Dy + uvB * w1Dy + uvC * w2Dy;

                int row = y - minY;
                float w0Row = w0Base + row * w0Dy;
                float w1Row = w1Base + row * w1Dy;
                var uvRow = uvBase + uvStepY * row;

                for (int x = minX; x <= maxX; x++)
                {
                    int maskIndex = rowMaskStart + (x >> 3);
                    byte sampleBit = (byte)(1 << (x & 7));

                    if ((Output[maskIndex] & sampleBit) == 0 &&
                        (!UseRequiredMask || (RequiredMask[maskIndex] & sampleBit) != 0))
                    {
                        float w2 = 1f - w0Row - w1Row;

                        if (w0Row >= EdgeEpsilon && w1Row >= EdgeEpsilon && w2 >= EdgeEpsilon && IsOpaque(uvRow))
                            Output[maskIndex] |= sampleBit;
                    }

                    w0Row += w0Dx;
                    w1Row += w1Dx;
                    uvRow += uvStepX;
                }
            }
        }

        private bool IsOpaque(float2 uv)
        {
            int x = (int)(uv.x * AlphaWidth);
            int y = (int)(uv.y * AlphaHeight);
            x = x < 0 ? 0 : x >= AlphaWidth ? AlphaWidth - 1 : x;
            y = y < 0 ? 0 : y >= AlphaHeight ? AlphaHeight - 1 : y;
            int index = y * AlphaWidth + x;
            return (OpaquePixels[index >> 3] & (1 << (index & 7))) != 0;
        }

        private static float Edge(float2 a, float2 b, float2 point)
        {
            return (b.x - a.x) * (point.y - a.y) - (b.y - a.y) * (point.x - a.x);
        }
    }

    [BurstCompile]
    internal struct SpriteOverlapCountOccluderHitsJob : IJobParallelFor
    {
        [ReadOnly] public NativeArray<byte> TargetMask;
        [ReadOnly] public NativeArray<byte> OccluderMasks;
        [WriteOnly] public NativeArray<int> HitCounts;
        public int MaskCount;

        public void Execute(int candidateIndex)
        {
            int offset = candidateIndex * MaskCount;
            int hitCount = 0;

            for (int i = 0; i < MaskCount; i++)
                hitCount += math.countbits((uint)(TargetMask[i] & OccluderMasks[offset + i]));

            HitCounts[candidateIndex] = hitCount;
        }
    }

    [BurstCompile]
    internal struct SpriteOverlapCountCoveredPixelsJob : IJobParallelFor
    {
        [ReadOnly] public NativeArray<byte> TargetMask;
        [ReadOnly] public NativeArray<byte> OccluderMasks;
        [WriteOnly] public NativeArray<int> CoveredPixelCounts;
        public int MaskCount;
        public int CandidateCount;
        public int BytesPerBatch;

        public void Execute(int batchIndex)
        {
            int start = batchIndex * BytesPerBatch;
            int end = math.min(start + BytesPerBatch, MaskCount);
            int coveredPixels = 0;

            for (int i = start; i < end; i++)
            {
                byte combinedMask = 0;

                for (int candidateIndex = 0; candidateIndex < CandidateCount; candidateIndex++)
                    combinedMask |= OccluderMasks[candidateIndex * MaskCount + i];

                coveredPixels += math.countbits((uint)(TargetMask[i] & combinedMask));
            }

            CoveredPixelCounts[batchIndex] = coveredPixels;
        }
    }
}