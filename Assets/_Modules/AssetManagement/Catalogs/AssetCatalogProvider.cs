using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Modules.AssetManagement.Data;
using Modules.Tools.Debug;
using Modules.Util.SystemUtil.Extensions;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using VContainer;

namespace Modules.AssetManagement.Catalogs
{
    public sealed class AssetCatalogProvider : IAssetCatalogProvider
    {
        private readonly Dictionary<Type, AssetData> _assets = new();
        private readonly CatalogsCollection _catalogs;

        [Inject]
        public AssetCatalogProvider(AssetReference catalogsReference)
        {
            _catalogs = catalogsReference.LoadAssetAsync<CatalogsCollection>().WaitForCompletion();
        }

        public T Get<T>() where T : AssetCatalog
        {
            if (TryGetAsset(out var type, out T asset))
                return asset;

            if (!TryGetAssetReference<T>(type, out var reference))
                return null;

            var handle = reference.LoadAssetAsync<T>();
            asset = handle.WaitForCompletion();

            if (asset)
            {
                _assets[type] = new AssetData { Asset = asset, Reference = reference };
                return asset;
            }

            this.LogError($"[{type.Name}]: Failed loading (GUID: {reference.AssetGUID})");
            handle.Release();
            return null;
        }

        public async UniTask<T> GetAsync<T>() where T : AssetCatalog
        {
            if (TryGetAsset(out var type, out T asset))
                return asset;

            if (!TryGetAssetReference<T>(type, out var reference))
                return null;

            var handle = reference.LoadAssetAsync<T>();
            await handle.Task;

            if (handle.Status == AsyncOperationStatus.Succeeded)
            {
                asset = handle.Result;

                if (asset)
                {
                    _assets[type] = new AssetData { Asset = asset, Reference = reference };
                    return asset;
                }
            }

            this.LogError($"[{type.Name}]: Failed loading (GUID: {reference.AssetGUID})");
            handle.Release();
            return null;
        }

        public void Release<T>() where T : AssetCatalog
        {
            var type = typeof(T);

            if (!_assets.TryGetValue(type, out var data))
                return;

            if (data == null)
            {
                _assets.Remove(type);
                return;
            }

            data.Reference.ReleaseAsset();
            _assets.Remove(type);
        }

        private bool TryGetAsset<T>(out Type type, out T value) where T : AssetCatalog
        {
            type = typeof(T);

            if (_assets.TryGetValue(type, out var data))
            {
                if (data != null)
                {
                    value = (T)data.Asset;
                    return true;
                }

                this.Log($"[{type.Name}]: failed getting from cache");
            }

            value = null;
            return false;
        }

        private bool TryGetAssetReference<T>(Type type, out AssetReference reference) where T : AssetCatalog
        {
            reference = _catalogs.Get<T>();

            if (reference != null && !reference.AssetGUID.IsNullOrEmpty())
                return true;

            this.LogWarning($"[{type.Name}]: failed getting AssetReference");
            return false;
        }
    }
}