using Cysharp.Threading.Tasks;

namespace Modules.GameStateManagement
{
    public interface IGameStateMachine
    {
        UniTask Enter<T>() where T : class, IState;
        UniTask Enter<TState, TPayload>(TPayload payload) where TState : class, IPayloadedState<TPayload>;
        void Add<T>(T state) where T : class, IState;
        IExitableState ActiveState { get; }
    }
}