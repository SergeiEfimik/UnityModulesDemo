using Cysharp.Threading.Tasks;
using Modules.SceneManagement.Scenes;
using Modules.UI.Loading.Views;

namespace Modules.SceneManagement
{
    public interface ISceneLoader
    {
        IProgressView LoadingProgress { get; }
        UniTask ShowGameLoading();
        UniTask HideLoading();
        UniTask Load<T>() where T : ISceneAsset;
        UniTask Reload();
        UniTask LoadAdditional<T>() where T : ISceneAsset;
        UniTask UnloadAdditional<T>() where T : ISceneAsset;
    }
}