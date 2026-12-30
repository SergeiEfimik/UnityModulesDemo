using System;
using Cysharp.Threading.Tasks;
using Modules.AssetManagement.Catalogs;
using Modules.Scopes.Data;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Modules.AssetManagement.Objects
{
    public interface IObjectProvider
    {
        public T Get<T>(
            IAssetCatalog catalog,
            Transform parent = null,
            Scope resolveWithScope = Scope.None,
            bool addToDontDestroyOnLoad = false) where T : MonoBehaviour, IAsset;

        public T Get<T, TAsset>(
            IAssetCatalog catalog,
            Transform parent = null,
            Scope resolveWithScope = Scope.None,
            bool addToDontDestroyOnLoad = false)
            where T : Component
            where TAsset : MonoBehaviour, IAsset;

        public T Get<T>(
            AssetReference reference,
            Transform parent = null,
            Scope resolveWithScope = Scope.None,
            bool addToDontDestroyOnLoad = false) where T : Component;

        public GameObject Get(
            AssetReference reference,
            Transform parent = null,
            Scope resolveWithScope = Scope.None,
            bool addToDontDestroyOnLoad = false);

        public Component Get(
            Type type,
            AssetReference reference,
            Transform parent = null,
            Scope resolveWithScope = Scope.None,
            bool addToDontDestroyOnLoad = false);

        public UniTask<T> GetAsync<T>(
            IAssetCatalog catalog,
            Transform parent = null,
            Scope resolveWithScope = Scope.None,
            bool addToDontDestroyOnLoad = false) where T : MonoBehaviour, IAsset;

        public UniTask<T> GetAsync<T, TAsset>(
            IAssetCatalog catalog,
            Transform parent = null,
            Scope resolveWithScope = Scope.None,
            bool addToDontDestroyOnLoad = false)
            where T : Component
            where TAsset : MonoBehaviour, IAsset;

        public UniTask<T> GetAsync<T>(
            AssetReference reference,
            Transform parent = null,
            Scope resolveWithScope = Scope.None,
            bool addToDontDestroyOnLoad = false) where T : Component;

        public UniTask<GameObject> GetAsync(
            AssetReference reference,
            Transform parent = null,
            Scope resolveWithScope = Scope.None,
            bool addToDontDestroyOnLoad = false);

        public UniTask<Component> GetAsync(
            Type type,
            AssetReference reference,
            Transform parent = null,
            Scope resolveWithScope = Scope.None,
            bool addToDontDestroyOnLoad = false);
    }
}