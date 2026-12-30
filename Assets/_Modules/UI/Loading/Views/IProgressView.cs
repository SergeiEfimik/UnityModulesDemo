namespace Modules.UI.Loading.Views
{
    public interface IProgressView
    {
        bool IsLoaded { get; }
        void StartProgress();
        void StopProgress();
    }
}