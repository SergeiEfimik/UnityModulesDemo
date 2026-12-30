using Cysharp.Threading.Tasks;

namespace Modules.GameStateManagement
{
    public interface IExitableState
    {
        UniTask Exit();
    }
}