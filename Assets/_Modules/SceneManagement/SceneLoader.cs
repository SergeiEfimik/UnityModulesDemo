using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Modules.ApplicationSpecific;
using Modules.AssetManagement.Catalogs;
using Modules.SceneManagement.Scenes;
using Modules.Tools.Debug;
using Modules.UI.Loading.Views;
using Modules.UI.UIViewSystem.Management;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;
using VContainer;
using VContainer.Unity;

namespace Modules.SceneManagement
{
    public sealed class SceneLoader : ISceneLoader
    {
        private const float MinLoadTime = 2f;

        private readonly IAssetCatalogProvider _catalogProvider;
        private readonly IUIService _uiService;
        private readonly IGameActivity _gameActivity;
        private readonly IObjectResolver _resolver;

        private readonly Dictionary<Type, Func<UniTask>> _loadActions = new();
        private readonly Dictionary<Type, AsyncOperationHandle<SceneInstance>> _additionalSceneHandles = new();

        private BaseSceneCatalog _baseScenes;
        private AdditionalSceneCatalog _additionalScenes;

        private AsyncOperationHandle<SceneInstance> _currentSceneHandle;
        private Type _currentScene;

        private ApplicationLoadingScreen _applicationLoading;
        private SceneLoadingScreen _sceneLoading;

        [Inject]
        public SceneLoader(
            IAssetCatalogProvider catalogProvider,
            IUIService uiService,
            IGameActivity gameActivity,
            LifetimeScope lifetimeScope)
        {
            _catalogProvider = catalogProvider;
            _uiService = uiService;
            _gameActivity = gameActivity;
            _resolver = lifetimeScope.Container;
        }

        public IProgressView LoadingProgress => _applicationLoading;

        private BaseSceneCatalog BaseScenes
        {
            get
            {
                if (!_baseScenes)
                    _baseScenes = _catalogProvider.Get<BaseSceneCatalog>();

                return _baseScenes;
            }
        }

        private AdditionalSceneCatalog AdditionalScenes
        {
            get
            {
                if (!_additionalScenes)
                    _additionalScenes = _catalogProvider.Get<AdditionalSceneCatalog>();

                return _additionalScenes;
            }
        }

        public async UniTask ShowGameLoading()
        {
            _applicationLoading = await _uiService.OpenAsync<ApplicationLoadingScreen>();
        }

        public async UniTask HideLoading()
        {
            _gameActivity.ConfigureForGameplay();

            if (_applicationLoading)
            {
                _applicationLoading.StopProgress();
                await UniTask.WaitUntil(() => _applicationLoading.IsLoaded);
                _applicationLoading.CloseSelf().Forget();
                return;
            }

            if (_sceneLoading)
                _sceneLoading.CloseSelf().Forget();
        }

        public async UniTask Load<T>() where T : ISceneAsset
        {
            _gameActivity.ConfigureForSceneLoad();
            var startLoadingTime = DateTime.UtcNow;

            await ShowLoadingScreen();
            await ChangeScene<EmptyScene>();
            await ChangeScene<T>();

            // TODO: refactor this
            // HACK: а temporary solution for injection into objects that are already in scene
            InjectToExistingObjects();

            _currentScene = typeof(T);

            if (!_loadActions.ContainsKey(_currentScene))
                _loadActions[_currentScene] = async () => await Load<T>();

            double loadingTime = (DateTime.UtcNow - startLoadingTime).TotalSeconds;

            if (loadingTime < MinLoadTime)
                await UniTask.Delay(TimeSpan.FromSeconds(MinLoadTime - loadingTime));
        }

        public async UniTask Reload()
        {
            if (_loadActions.TryGetValue(_currentScene, out var action))
                await action();
        }

        public async UniTask LoadAdditional<T>() where T : ISceneAsset
        {
            var type = typeof(T);

            if (_additionalSceneHandles.TryGetValue(type, out var handle) && handle.IsValid())
            {
                this.LogWarning($"Scene {type} has already been loaded");
                return;
            }

            var asset = AdditionalScenes.Get<T>();
            handle = asset.LoadSceneAsync(LoadSceneMode.Additive);
            await handle.Task;
            _additionalSceneHandles[type] = handle;
        }

        public async UniTask UnloadAdditional<T>() where T : ISceneAsset
        {
            if (_additionalSceneHandles.TryGetValue(typeof(T), out var handle))
                await Unload(handle);
        }

        private static async UniTask Unload(AsyncOperationHandle<SceneInstance> handle)
        {
            if (handle.IsValid())
                await Addressables.UnloadSceneAsync(handle);
        }

        private async UniTask ChangeScene<T>() where T : ISceneAsset
        {
            var previousSceneHandle = _currentSceneHandle;
            var asset = BaseScenes.Get<T>();
            await UniTask.WaitWhile(asset.IsValid);
            _currentSceneHandle = asset.LoadSceneAsync();
            await _currentSceneHandle.Task;
            await Unload(previousSceneHandle);
        }

        private async UniTask ShowLoadingScreen()
        {
            if (_applicationLoading)
                return;

            if (_sceneLoading)
                await _sceneLoading.ShowSelf();
            else
                _sceneLoading = await _uiService.OpenAsync<SceneLoadingScreen>();
        }

        private void InjectToExistingObjects()
        {
            var rootObjects = SceneManager.GetActiveScene().GetRootGameObjects();

            foreach (var go in rootObjects)
            {
                if (go)
                    _resolver.InjectGameObject(go);
            }
        }
    }
}