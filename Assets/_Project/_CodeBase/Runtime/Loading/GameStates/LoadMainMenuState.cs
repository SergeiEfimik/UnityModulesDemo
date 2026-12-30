using CodeBase.Runtime.Meta.MainMenu;
using CodeBase.Runtime.Meta.MainMenu.Scenes;
using Cysharp.Threading.Tasks;
using Modules.GameStateManagement;
using Modules.SceneManagement;
using VContainer.Unity;

namespace CodeBase.Runtime.Loading.GameStates
{
    public sealed class LoadMainMenuState : IState, IInitializable
    {
        private readonly IGameStateMachine _stateMachine;
        private readonly ISceneLoader _sceneLoader;

        public LoadMainMenuState(
            IGameStateMachine stateMachine,
            ISceneLoader sceneLoader)
        {
            _stateMachine = stateMachine;
            _sceneLoader = sceneLoader;
        }

        public void Initialize()
        {
            _stateMachine.Add(this);
        }

        public async UniTask Enter()
        {
            await _sceneLoader.Load<MainMenuScene>();
            _stateMachine.Enter<MainMenuState>().Forget();
        }

        public UniTask Exit() => UniTask.CompletedTask;
    }
}