using System.Threading;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using R3;
using UnityEngine;
using UnityEngine.UI;

namespace CodeBase.Runtime.Meta.MainMenu.UI
{
    public sealed class MainMenuView : MonoBehaviour
    {
        [SerializeField] private Button _newGameButton;
        [SerializeField] private Button _continueButton;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _exitButton;
        [SerializeField] private Animator _animator;

        private MainMenuViewModel _viewModel;

        public void Initialize(MainMenuViewModel viewModel)
        {
            _viewModel = viewModel;

            // 1. Bind ViewModel properties -> View UI elements
            _viewModel.IsVisible
                .SubscribeAwait(async (value, ct) => await SetVisible(value, ct), AwaitOperation.Switch)
                .AddTo(this);

            // 2. Bind View inputs -> ViewModel commands
            _newGameButton.OnClickAsObservable()
                .Subscribe(_ => _viewModel.RequestNewGame())
                .AddTo(this);

            _continueButton.OnClickAsObservable()
                .Subscribe(_ => _viewModel.RequestContinue())
                .AddTo(this);

            _settingsButton.OnClickAsObservable()
                .Subscribe(_ => _viewModel.RequestSettings())
                .AddTo(this);

            _exitButton.OnClickAsObservable()
                .Subscribe(_ => _viewModel.RequestExit())
                .AddTo(this);
        }

        public void Show() => _viewModel.Show();
        public void Hide() => _viewModel.Hide();

        private async UniTask SetVisible(bool isVisible, CancellationToken ct)
        {
            if (isVisible)
            {
                await PlayVisibleAnimation(true, ct);
                SetInteractable(true);
            }
            else
            {
                SetInteractable(false);
                await PlayVisibleAnimation(false, ct);
            }
        }

        private async Task PlayVisibleAnimation(bool isVisible, CancellationToken ct)
        {
            gameObject.SetActive(isVisible);
            await UniTask.CompletedTask;
        }

        private void SetInteractable(bool interactable)
        {
            _newGameButton.interactable = interactable;
            _continueButton.interactable = interactable;
            _settingsButton.interactable = interactable;
            _exitButton.interactable = interactable;
        }
    }
}