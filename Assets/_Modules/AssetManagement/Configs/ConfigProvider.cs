using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Modules.AssetManagement.Catalogs;
using Modules.AssetManagement.Data;
using Modules.Tools.Debug;
using Modules.Util.SystemUtil.Extensions;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using VContainer;

namespace Modules.AssetManagement.Configs
{
    public sealed class ConfigProvider : IConfigProvider
    {
        private readonly Dictionary<Type, AssetData> _assets = new();

        [Inject]
        public ConfigProvider() { }

        public T Get<T>(IAssetCatalog catalog) where T : ScriptableObject, IAsset
        {
            if (TryGetAsset(out var type, out T asset))
                return asset;

            if (!TryGetAssetReference<T>(catalog, type, out var reference))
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

        public async UniTask<T> GetAsync<T>(IAssetCatalog catalog) where T : ScriptableObject, IAsset
        {
            if (TryGetAsset(out var type, out T asset))
                return asset;

            if (!TryGetAssetReference<T>(catalog, type, out var reference))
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

        public void Release<T>() where T : ScriptableObject, IAsset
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

        private bool TryGetAsset<T>(out Type type, out T value) where T : ScriptableObject, IAsset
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

        private bool TryGetAssetReference<T>(IAssetCatalog catalog, Type type, out AssetReference reference)
            where T : ScriptableObject, IAsset
        {
            reference = catalog?.Get<T>();

            if (reference != null && !reference.AssetGUID.IsNullOrEmpty())
                return true;

            this.LogWarning($"[{type.Name}]: failed getting AssetReference");
            return false;
        }
    }
}