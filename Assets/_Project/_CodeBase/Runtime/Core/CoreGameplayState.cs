using CodeBase.Runtime.Common.UI.CursorControl;
using CodeBase.Runtime.Core.GameMap;
using CodeBase.Runtime.Core.GameMap.MapCameraControl;
using CodeBase.Runtime.Core.GameMap.Moving;
using CodeBase.Runtime.Core.GameMap.UI;
using Cysharp.Threading.Tasks;
using Modules.AssetManagement.Catalogs;
using Modules.AssetManagement.Configs;
using Modules.Audio;
using Modules.Audio.Data;
using Modules.CameraControl;
using Modules.GameStateManagement;
using Modules.SceneManagement;
using Modules.Scopes;
using Modules.UI.UIViewSystem.Management;
using VContainer;
using VContainer.Unity;

namespace CodeBase.Runtime.Core
{
    public sealed class CoreGameplayState : IState, IInitializable
    {
        private readonly IGameStateMachine _stateMachine;
        private readonly IScopeProvider _scopeProvider;
        private readonly IAssetCatalogProvider _catalogProvider;
        private readonly IConfigProvider _configProvider;
        private readonly ISceneLoader _sceneLoader;
        private readonly IUIService _uiService;
        private readonly IAudioService _audioService;
        private readonly ICameraService _cameraService;
        private readonly ICursorController _cursorController;
        private ICameraController _cameraController;

        [Inject]
        public CoreGameplayState(
            IGameStateMachine stateMachine,
            IScopeProvider scopeProvider,
            IAssetCatalogProvider catalogProvider,
            IConfigProvider configProvider,
            ISceneLoader sceneLoader,
            IUIService uiService,
            IAudioService audioService,
            ICameraService cameraService,
            ICursorController cursorController)
        {
            _stateMachine = stateMachine;
            _scopeProvider = scopeProvider;
            _catalogProvider = catalogProvider;
            _configProvider = configProvider;
            _sceneLoader = sceneLoader;
            _uiService = uiService;
            _audioService = audioService;
            _cameraService = cameraService;
            _cursorController = cursorController;
        }

        public void Initialize()
        {
            _stateMachine.Add(this);
        }

        public async UniTask Enter()
        {
            _audioService.SwitchMusic(AudioSampleId.MusicGame);
            await Setup();
            await _sceneLoader.HideLoading();
            _cursorController.Enable();
            // TODO: enable camera moving only for corresponding game states
            _cameraController.Enable();
        }

        public async UniTask Exit()
        {
            _cursorController.ResetToDefault();
            _scopeProvider.ReleaseSceneScope();
            await UniTask.CompletedTask;
        }

        private async UniTask Setup()
        {
            var gameMapAssets = _catalogProvider.Get<GameMapAssetCatalog>();
            var movingConfig = _configProvider.Get<MovingConfig>(gameMapAssets);
            var cameraConfig = _configProvider.Get<CameraConfig>(gameMapAssets);
            var camera = _cameraService.Camera;

            var resolver = _scopeProvider.CreateChildAsSceneScope(builder =>
            {
                builder.Register(_ => movingConfig, Lifetime.Scoped);
                builder.Register(_ => cameraConfig, Lifetime.Scoped);

                builder.UseEntryPoints(entryPoints =>
                {
                    entryPoints.Add<CameraController>()
                        .WithParameter(camera);
                });
            });

            _cameraController = resolver.Resolve<ICameraController>();
#if UNITY_EDITOR
            camera.gameObject.AddComponent<CameraControlInspector>()
                .Inject(_cameraController);
#endif
            await _uiService.OpenAsync<GameUIView>();
            await UniTask.CompletedTask;
        }
    }
}