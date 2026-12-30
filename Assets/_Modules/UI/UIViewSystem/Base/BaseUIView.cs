using System;
using Cysharp.Threading.Tasks;
using Modules.Animations;
using Modules.AssetManagement.Objects;
using Modules.Audio;
using Modules.Audio.Data;
using Modules.Input;
using Modules.Tools.Debug;
using Modules.UI.UIViewSystem.Management;
using Modules.Util.UnityUtil.Extensions;
using Modules.Vibrations;
using R3;
using UnityEngine;
using UnityEngine.UI;
using VContainer;
using VContainer.Unity;

namespace Modules.UI.UIViewSystem.Base
{
    public abstract class BaseUIView : InjectableMonoBehaviourAsset
    {
        [NonSerialized]
        public readonly Subject<Unit> OnClose = new();

        private UIViewAnimator _animator;

        private IInputService _inputService;
        private IAudioService _audioService;
        private IVibrationService _vibrationService;
        private IActiveUIView _activeView;
        private GameObject _canvasObject;
        private UIViewAnimator _overlayAnimator;
        private Button _overlayButton;

        private UIViewState _state;

        private bool _destroyOnClose = true;

        [Inject]
        public override void Construct(LifetimeScope scope)
        {
            base.Construct(scope);
            _inputService = Resolve<IInputService>();
            _audioService = Resolve<IAudioService>();
            _vibrationService = Resolve<IVibrationService>();
        }

        public Canvas Canvas { get; private set; }

        protected virtual Button CloseButton { get; }

        protected CompositeDisposable Disposable { get; private set; } = new();
        protected BaseUIViewContext Context { get; private set; }

        public void Link(
            IActiveUIView activeView,
            UIViewCanvasReferences references)
        {
            _activeView = activeView;
            Canvas = references.Canvas;
            _canvasObject = Canvas.gameObject;
            _overlayAnimator = references.OverlayAnimator;
            _overlayButton = references.OverlayButton;
            _state = UIViewState.Injected;
        }

        public void Initialize(BaseUIViewContext context)
        {
            Context = context;
            Disposable ??= new CompositeDisposable();
            _inputService.UICancel -= OnBackButtonClicked;
            _inputService.UICancel += OnBackButtonClicked;

            if (_overlayButton)
                _overlayButton.onClick.AddListener(OnClickOverlay);

            if (CloseButton)
                CloseButton.onClick.AddListener(OnClickCloseButton);

            SetCloseInteractable(true);
            _state = UIViewState.Initialized;
        }

        public virtual async UniTask InitializeAsync() => await UniTask.CompletedTask;
        public virtual async UniTask RenderAsync() => await ShowSelf();

        public virtual async UniTask ShowSelf(Action afterShowCallback = null)
        {
            if (_state is UIViewState.Opening or UIViewState.Opened)
            {
                this.LogWarning($"Try to show UIView [{GetType().Name}] but actually it's [{_state}]");
                return;
            }

            _state = UIViewState.Opening;
            Disposable ??= new CompositeDisposable();
            _canvasObject.SetActive(true);

            if (_overlayAnimator)
                _overlayAnimator.Open();

            if (_animator)
            {
                _animator.gameObject.SetActive(false);
                Canvas.enabled = true;
                await BeforeShow();
                _animator.gameObject.SetActive(true);
                _animator.Open();
            }
            else
            {
                Canvas.enabled = true;
                await BeforeShow();
            }

            afterShowCallback?.Invoke();
            _state = UIViewState.Opened;
        }

        public virtual async UniTask CloseSelf(Action callback = null)
        {
            if (_state is UIViewState.Closing or UIViewState.Closed)
            {
                this.LogWarning($"Try to close UIView [{GetType().Name}] but actually it's [{_state}]");
                return;
            }

            _state = UIViewState.Closing;
            SetCloseInteractable(false);

            _inputService.UICancel -= OnBackButtonClicked;

            if (_overlayButton)
                _overlayButton.onClick.RemoveListener(OnClickOverlay);

            if (CloseButton)
                CloseButton.onClick.RemoveListener(OnClickCloseButton);

            if (_overlayAnimator)
                _overlayAnimator.Close();

            if (_animator)
                _animator.Close();

            await UniTask.WhenAll(
                UniTask.WaitUntil(() =>
                    (!_overlayAnimator || _overlayAnimator.InEmptyState) &&
                    (!_animator || _animator.InEmptyState)),
                CustomCloseAnimation());

            if (_canvasObject)
                _canvasObject.SetActive(false);

            OnClose?.OnNext(Unit.Default);

            callback?.Invoke();

            Dispose();
            _state = UIViewState.Closed;
        }

        public void SetDestroyOnClose(bool destroyOnClose)
        {
            _destroyOnClose = destroyOnClose;
        }

        protected virtual async UniTask BeforeShow() => await UniTask.CompletedTask;
        protected virtual void OnClickCloseButton() => CloseSelf().Forget();
        protected virtual UniTask CustomCloseAnimation() => UniTask.CompletedTask;

        // HACK: for native back button action we use fallback via close button or overlay in UI
        protected virtual void ClickClose()
        {
            if (CloseButton && CloseButton.interactable)
                CloseButton.onClick?.Invoke();
            else if (_overlayButton && _overlayButton.interactable)
                _overlayButton.onClick?.Invoke();
        }

        protected void OnBackButtonClicked()
        {
            if (!_activeView.IsActive(this))
                return;

            ClickClose();
        }

        protected override void OnDestroy()
        {
            if (Disposable is { IsDisposed: false })
                Disposable.Dispose();

            base.OnDestroy();
            _state = UIViewState.Destroyed;
        }

        protected void SetCloseInteractable(bool status)
        {
            if (CloseButton)
                CloseButton.interactable = status;

            if (_overlayButton)
                _overlayButton.interactable = status;
        }

        protected void SetCloseButtonActive(bool status)
        {
            if (CloseButton)
                CloseButton.SetActive(status);
        }

        private void Dispose()
        {
            if (Disposable is { IsDisposed: false })
                Disposable.Dispose();

            if (_state != UIViewState.Destroyed && _destroyOnClose && gameObject)
                Destroy(gameObject);
        }

        private void OnClickOverlay()
        {
            _audioService.Play(AudioSampleId.DefaultButtonClick);
            _vibrationService.PlayLightImpact();
            OnClickCloseButton();
        }

#if UNITY_EDITOR
        protected void OnValidate()
        {
            if (_animator)
                return;

            _animator = GetComponentInChildren<UIViewAnimator>();

            if (_animator)
                this.SetDirty();
        }
#endif
    }
}