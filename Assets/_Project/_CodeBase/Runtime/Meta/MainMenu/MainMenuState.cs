using CodeBase.Runtime.Common.UI.CursorControl;
using CodeBase.Runtime.Meta.MainMenu.UI;
using Cysharp.Threading.Tasks;
using Modules.Audio;
using Modules.Audio.Data;
using Modules.GameStateManagement;
using Modules.SceneManagement;
using Modules.Scopes;
using Modules.UI.UIViewSystem.Management;
using VContainer;
using VContainer.Unity;

namespace CodeBase.Runtime.Meta.MainMenu
{
    public sealed class MainMenuState : IState, IInitializable
    {
        private readonly IGameStateMachine _stateMachine;
        private readonly IScopeProvider _scopeProvider;
        private readonly ISceneLoader _sceneLoader;
        private readonly IUIService _uiService;
        private readonly IAudioService _audioService;
        private readonly ICursorController _cursorController;

        [Inject]
        public MainMenuState(
            IGameStateMachine stateMachine,
            IScopeProvider scopeProvider,
            ISceneLoader sceneLoader,
            IUIService uiService,
            IAudioService audioService,
            ICursorController cursorController)
        {
            _stateMachine = stateMachine;
            _scopeProvider = scopeProvider;
            _sceneLoader = sceneLoader;
            _uiService = uiService;
            _audioService = audioService;
            _cursorController = cursorController;
        }

        public void Initialize()
        {
            _stateMachine.Add(this);
        }

        public async UniTask Enter()
        {
            _audioService.SwitchMusic(AudioSampleId.MusicMainMenu);
            await Setup();
            await _uiService.OpenAsync<MainMenuScreen>();
            await _uiService.OpenAsync<MainMenuPopup>(new MainMenuPopupContext(MainMenuPopupOpenView.MainMenu));
            await _sceneLoader.HideLoading();
            _cursorController.Enable();
        }

        public async UniTask Exit()
        {
            _scopeProvider.ReleaseSceneScope();
            _cursorController.Disable();
            await UniTask.CompletedTask;
        }

        private async UniTask Setup()
        {
            _scopeProvider.CreateChildAsSceneScope(_ => { });
            await UniTask.CompletedTask;
        }
    }
}