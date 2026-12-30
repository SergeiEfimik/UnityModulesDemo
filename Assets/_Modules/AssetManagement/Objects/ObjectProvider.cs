using System;
using Cysharp.Threading.Tasks;
using Modules.AssetManagement.Catalogs;
using Modules.Scopes;
using Modules.Scopes.Data;
using Modules.Tools.Debug;
using Modules.Util.UnityUtil.Extensions;
using UnityEngine;
using UnityEngine.AddressableAssets;
using VContainer;
using VContainer.Unity;
using Object = UnityEngine.Object;

namespace Modules.AssetManagement.Objects
{
    public sealed class ObjectProvider : IObjectProvider
    {
        private readonly IResolverGetter _resolverGetter;

        [Inject]
        public ObjectProvider(IResolverGetter resolverGetter)
        {
            _resolverGetter = resolverGetter;
        }

        public T Get<T>(
            IAssetCatalog catalog,
            Transform parent = null,
            Scope resolveWithScope = Scope.None,
            bool addToDontDestroyOnLoad = false) where T : MonoBehaviour, IAsset
        {
            return Get<T>(catalog.Get<T>(), parent, resolveWithScope, addToDontDestroyOnLoad);
        }

        public T Get<T, TAsset>(
            IAssetCatalog catalog,
            Transform parent = null,
            Scope resolveWithScope = Scope.None,
            bool addToDontDestroyOnLoad = false)
            where T : Component
            where TAsset : MonoBehaviour, IAsset
        {
            return Get<T>(catalog.Get<TAsset>(), parent, resolveWithScope, addToDontDestroyOnLoad);
        }

        public T Get<T>(
            AssetReference reference,
            Transform parent = null,
            Scope resolveWithScope = Scope.None,
            bool addToDontDestroyOnLoad = false) where T : Component
        {
            var handle = reference.InstantiateAsync(parent);
            var gameObject = handle.WaitForCompletion();
            return TryPrepareGameObject(resolveWithScope, gameObject, addToDontDestroyOnLoad, reference.AssetGUID)
                ? ReturnComponent<T>(reference, gameObject)
                : null;
        }

        public GameObject Get(
            AssetReference reference,
            Transform parent = null,
            Scope resolveWithScope = Scope.None,
            bool addToDontDestroyOnLoad = false)
        {
            var handle = reference.InstantiateAsync(parent);
            var gameObject = handle.WaitForCompletion();
            TryPrepareGameObject(resolveWithScope, gameObject, addToDontDestroyOnLoad, reference.AssetGUID);
            return gameObject;
        }

        public Component Get(
            Type type,
            AssetReference reference,
            Transform parent = null,
            Scope resolveWithScope = Scope.None,
            bool addToDontDestroyOnLoad = false)
        {
            var handle = reference.InstantiateAsync(parent);
            var gameObject = handle.WaitForCompletion();
            return TryPrepareGameObject(resolveWithScope, gameObject, addToDontDestroyOnLoad, reference.AssetGUID)
                ? ReturnComponent(type, reference, gameObject)
                : null;
        }

        public async UniTask<T> GetAsync<T>(
            IAssetCatalog catalog,
            Transform parent = null,
            Scope resolveWithScope = Scope.None,
            bool addToDontDestroyOnLoad = false) where T : MonoBehaviour, IAsset
        {
            return await GetAsync<T>(catalog.Get<T>(), parent, resolveWithScope, addToDontDestroyOnLoad);
        }

        public async UniTask<T> GetAsync<T, TAsset>(
            IAssetCatalog catalog,
            Transform parent = null,
            Scope resolveWithScope = Scope.None,
            bool addToDontDestroyOnLoad = false)
            where T : Component
            where TAsset : MonoBehaviour, IAsset
        {
            return await GetAsync<T>(catalog.Get<TAsset>(), parent, resolveWithScope, addToDontDestroyOnLoad);
        }

        public async UniTask<T> GetAsync<T>(
            AssetReference reference,
            Transform parent = null,
            Scope resolveWithScope = Scope.None,
            bool addToDontDestroyOnLoad = false) where T : Component
        {
            var handle = reference.InstantiateAsync(parent);
            await handle.Task;
            var gameObject = handle.Result;
            return TryPrepareGameObject(resolveWithScope, gameObject, addToDontDestroyOnLoad, reference.AssetGUID)
                ? ReturnComponent<T>(reference, gameObject)
                : null;
        }

        public async UniTask<GameObject> GetAsync(
            AssetReference reference,
            Transform parent = null,
            Scope resolveWithScope = Scope.None,
            bool addToDontDestroyOnLoad = false)
        {
            var handle = reference.InstantiateAsync(parent);
            await handle.Task;
            var gameObject = handle.Result;
            TryPrepareGameObject(resolveWithScope, gameObject, addToDontDestroyOnLoad, reference.AssetGUID);
            return gameObject;
        }

        public async UniTask<Component> GetAsync(
            Type type,
            AssetReference reference,
            Transform parent = null,
            Scope resolveWithScope = Scope.None,
            bool addToDontDestroyOnLoad = false)
        {
            var handle = reference.InstantiateAsync(parent);
            await handle.Task;
            var gameObject = handle.Result;
            return TryPrepareGameObject(resolveWithScope, gameObject, addToDontDestroyOnLoad, reference.AssetGUID)
                ? ReturnComponent(type, reference, gameObject)
                : null;
        }

        private bool TryPrepareGameObject(Scope scope, GameObject gameObject, bool addToDontDestroyOnLoad, string guid)
        {
            if (!gameObject)
            {
                this.LogError($"Failed to instantiate GameObject for reference (GUID: {guid}).");
                return false;
            }

            gameObject.NormalizeName();

            if (addToDontDestroyOnLoad)
                Object.DontDestroyOnLoad(gameObject);

            if (scope != Scope.None)
                _resolverGetter.Get(scope).InjectGameObject(gameObject);

            return true;
        }

        private T ReturnComponent<T>(AssetReference reference, GameObject gameObject) where T : Component
        {
            if (!gameObject.TryGetComponent<T>(out var component))
                this.LogError(
                    $"Component of type {typeof(T).Name} not found on instantiated object '{gameObject.name}'" +
                    $" (GUID: {reference.AssetGUID}) or on his children");
            return component;
        }

        private Component ReturnComponent(Type type, AssetReference reference, GameObject gameObject)
        {
            if (!gameObject.TryGetComponent(type, out var component))
                this.LogError($"Component of type {type.Name} not found on instantiated object '{gameObject.name}'" +
                              $" (GUID: {reference.AssetGUID}) or on his children");
            return component;
        }
    }
}