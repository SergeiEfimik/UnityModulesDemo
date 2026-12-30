using Cysharp.Threading.Tasks;

namespace Modules.GameStateManagement
{
    public interface IPayloadedState<in TPayload> : IExitableState
    {
        UniTask Enter(TPayload payload);
    }
}