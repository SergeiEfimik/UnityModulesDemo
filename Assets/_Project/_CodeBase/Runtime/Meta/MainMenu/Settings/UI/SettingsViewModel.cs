using System;
using R3;

namespace CodeBase.Runtime.Meta.MainMenu.Settings.UI
{
    public sealed class SettingsViewModel : IDisposable
    {
        private readonly CompositeDisposable _disposables = new();

        public ReactiveProperty<bool> IsVisible { get; } = new(false);

        public void Show() => IsVisible.Value = true;
        public void Hide() => IsVisible.Value = false;

        public void Dispose()
        {
            _disposables?.Dispose();
        }
    }
}