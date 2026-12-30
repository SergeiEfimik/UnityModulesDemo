using Cysharp.Threading.Tasks;
using Unity.Scripting.LifecycleManagement;
using VContainer;

namespace Modules.GameStateManagement
{
    public partial class GameStateMachine : IGameStateMachine
    {
        [Inject]
        public GameStateMachine() { }

        public IExitableState ActiveState { get; private set; }

        public void Add<T>(T state) where T : class, IState
        {
            StateCache<T>.State = state;
        }

        public async UniTask Enter<T>() where T : class, IState
        {
            var state = await ChangeState<T>();
            await state.Enter();
        }

        public async UniTask Enter<TState, TPayload>(TPayload payload) where TState : class, IPayloadedState<TPayload>
        {
            var state = await ChangeState<TState>();
            await state.Enter(payload);
        }

        private async UniTask<T> ChangeState<T>() where T : class, IExitableState
        {
            if (ActiveState != null)
                await ActiveState.Exit();

            var state = GetState<T>();
            ActiveState = state;
            return state;
        }

        private static T GetState<T>() where T : class, IExitableState =>
            (T)StateCache<T>.State;

        private static partial class StateCache<T> where T : class, IExitableState
        {
            [AutoStaticsCleanup]
            public static IExitableState State;
        }
    }
}