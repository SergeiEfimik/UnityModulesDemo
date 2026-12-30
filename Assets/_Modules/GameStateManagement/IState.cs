using Cysharp.Threading.Tasks;

namespace Modules.GameStateManagement
{
    public interface IState : IExitableState
    {
        UniTask Enter();
    }
}