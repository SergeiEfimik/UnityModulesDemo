using System;
using CodeBase.Runtime.Loading.GameStates;
using Cysharp.Threading.Tasks;
using Modules.ApplicationSpecific;
using Modules.GameStateManagement;
using R3;

namespace CodeBase.Runtime.Meta.MainMenu.UI
{
    public sealed class MainMenuViewModel : IDisposable
    {
        private readonly IApplicationActivity _applicationActivity;
        private readonly IGameStateMachine _stateMachine;

        private readonly CompositeDisposable _disposables = new();

        public MainMenuViewModel(
            IApplicationActivity applicationActivity,
            IGameStateMachine stateMachine)
        {
            _applicationActivity = applicationActivity;
            _stateMachine = stateMachine;
        }

        public ReactiveProperty<bool> IsVisible { get; } = new(false);

        public void Show() => IsVisible.Value = true;
        public void Hide() => IsVisible.Value = false;

        public void RequestNewGame() { }

        public void RequestContinue()
        {
            _stateMachine.Enter<LoadCoreGameplayState>().Forget();
        }

        public void RequestSettings() { }

        public void RequestExit()
        {
            _applicationActivity.Quit();
        }

        public void Dispose()
        {
            IsVisible.Dispose();
            _disposables?.Dispose();
        }
    }
}