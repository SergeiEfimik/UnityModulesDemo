using CodeBase.Runtime.Core;
using CodeBase.Runtime.Core.GameMap.Scenes;
using Cysharp.Threading.Tasks;
using Modules.GameStateManagement;
using Modules.SceneManagement;
using VContainer.Unity;

namespace CodeBase.Runtime.Loading.GameStates
{
    public sealed class LoadCoreGameplayState : IState, IInitializable
    {
        private readonly IGameStateMachine _stateMachine;
        private readonly ISceneLoader _sceneLoader;

        public LoadCoreGameplayState(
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
            await _sceneLoader.Load<MapScene>();
            _stateMachine.Enter<CoreGameplayState>().Forget();
        }

        public UniTask Exit() => UniTask.CompletedTask;
    }
}