using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Modules.Animations;
using Modules.AssetManagement.Catalogs;
using Modules.AssetManagement.Configs;
using Modules.AssetManagement.Objects;
using Modules.Scopes.Data;
using Modules.UI.ScreenManagement;
using Modules.UI.UIViewSystem.Base;
using Modules.UI.UIViewSystem.Configs;
using Modules.UI.UIViewSystem.Data;
using Modules.Util.SystemUtil.Extensions;
using R3;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.UI;
using VContainer;
using VContainer.Unity;
using Object = UnityEngine.Object;

namespace Modules.UI.UIViewSystem.Management
{
    public sealed class UIService : IUIService, IActiveUIView, IInitializable, IDisposable
    {
        private readonly Dictionary<Type, BaseUIView> _openedViews = new();
        private readonly Dictionary<BaseUIView, BaseUIViewContext> _viewContexts = new();
        private readonly Dictionary<BaseUIView, Canvas> _viewToCanvas = new();
        private readonly Dictionary<Type, BaseUIView> _cachedView = new();
        private readonly Dictionary<Type, Canvas> _cachedCanvases = new();
        private readonly HashSet<BaseUIView> _onCloseSubscribed = new();

        private readonly LinkedList<BaseUIView> _activeViews = new();
        private readonly UIViewStack _uiViewStack = new();
        private readonly UIViewQueue _uiViewQueue = new();

        private readonly IObjectProvider _objectProvider;

        private readonly AssetReference _canvasAsset;
        private readonly AssetReference _safeAreaAsset;
        private readonly AssetReference _overlayAsset;
        private readonly UIViewsConfig _viewsConfig;

        private bool _suspendStackReopen;

        [Inject]
        public UIService(
            IAssetCatalogProvider catalogProvider,
            IConfigProvider configProvider,
            IObjectProvider objectProvider)
        {
            _objectProvider = objectProvider;

            var baseAssetCatalog = catalogProvider.Get<BaseAssetCatalog>();
            _viewsConfig = configProvider.Get<UIViewsConfig>(baseAssetCatalog);
            _canvasAsset = baseAssetCatalog.Get<CanvasAsset>();
            _safeAreaAsset = baseAssetCatalog.Get<SafeAreaRect>();
            _overlayAsset = baseAssetCatalog.Get<OverlayAsset>();
        }

        public event Action<BaseUIView> OnViewOpened;
        public event Action<BaseUIView> OnViewClosed;

        private BaseUIView ActiveView
        {
            get
            {
                _activeViews.RemoveNulls();
                return _activeViews.Last?.Value;
            }
            set
            {
                if (!value)
                    return;

                _activeViews.RemoveNulls();
                _activeViews.SetLast(value);
            }
        }

        public void Initialize()
        {
            _uiViewQueue.StartProcessing();
        }

        public async UniTask<T> OpenAsync<T>(BaseUIViewContext context = null, OpenMode openMode = OpenMode.Overlay)
            where T : BaseUIView
        {
            switch (openMode)
            {
                case OpenMode.Stack:
                    var activeView = ActiveView;

                    if (activeView && _viewContexts.TryGetValue(activeView, out var prevContext))
                    {
                        var activeViewType = activeView.GetType();
                        _uiViewStack.Push(activeViewType, prevContext);
                        _suspendStackReopen = true;

                        await Close(activeViewType);
                    }

                    var result = await OpenImmediate<T>(context);
                    _suspendStackReopen = false;

                    return result;

                // TODO: implement queue logic
                case OpenMode.Queue:
                case OpenMode.Overlay:
                default:
                    return await OpenImmediate<T>(context);
            }
        }

        public async UniTask Close<T>(Action callback = null) where T : BaseUIView => await Close(typeof(T), callback);
        public bool IsOpened<T>() where T : BaseUIView => _openedViews.ContainsKey(typeof(T));
        public bool IsActive(BaseUIView view) => view == ActiveView;
        public bool IsActive<T>() where T : BaseUIView => typeof(T) == ActiveView.GetType();

        private async UniTask<T> OpenImmediate<T>(BaseUIViewContext context) where T : BaseUIView
        {
            var type = typeof(T);

            if (_openedViews.TryGetValue(type, out var existingView) && existingView)
            {
                if (existingView.gameObject.activeInHierarchy)
                    return (T)existingView;

                _openedViews.Remove(type);
            }

            BaseUIView view;
            CanvasGroup canvasGroup = null;
            var config = _viewsConfig.Configs[type];

            if (config.IsCacheable
                && _cachedView.TryGetValue(type, out var cachedView) && cachedView
                && _cachedCanvases.TryGetValue(type, out var cachedCanvas) && cachedCanvas)
            {
                view = cachedView;

                ApplySortingOrder(cachedCanvas, config);

                view.gameObject.SetActive(true);
                _viewToCanvas[view] = cachedCanvas;
            }
            else
            {
                var references = CreateViewCanvasSync(type);
                canvasGroup = references.CanvasGroup;
                view = await _objectProvider.GetAsync<T>(config.Asset, references.Parent, config.Scope);
                view.Link(this, references);
                _viewToCanvas[view] = references.Canvas;

                if (config.Scope != Scope.Scene)
                    Object.DontDestroyOnLoad(references.Canvas.gameObject);

                if (config.IsCacheable)
                {
                    view.SetDestroyOnClose(false);
                    _cachedView[type] = view;
                    _cachedCanvases[type] = references.Canvas;
                }
            }

            _openedViews[type] = view;

            context ??= new BaseUIViewContext();
            view.Initialize(context);
            _viewContexts[view] = context;

            SubscribeOnClose(view, type);

            ActiveView = view;
            await view.InitializeAsync();

            if (canvasGroup)
                canvasGroup.alpha = 1;

            await view.RenderAsync();

            OnViewOpened?.Invoke(view);

            return (T)view;
        }

        private async UniTask Close(Type type, Action callback = null)
        {
            if (type == null)
                return;

            if (_openedViews.Remove(type, out var view))
                await view.CloseSelf(callback);
        }

        public bool HasUpperThan<T>() where T : BaseUIView
        {
            var view = GetUpper<BaseUIView>(new List<Type> { typeof(T) });
            return view;
        }

        public T GetOpenedView<T>() where T : BaseUIView
        {
            return _openedViews.TryGetValue(typeof(T), out var openedView)
                ? (T)openedView
                : null;
        }

        private T GetUpper<T>(List<Type> exclude = null) where T : BaseUIView
        {
            BaseUIView result = null;
            int sortingOrder = int.MinValue;

            foreach (var (view, canvas) in _viewToCanvas)
            {
                if (!view || !view.enabled || !canvas || !canvas.enabled ||
                    exclude?.Contains(view.GetType()) == true ||
                    sortingOrder >= canvas.sortingOrder)
                    continue;

                sortingOrder = canvas.sortingOrder;
                result = view;
            }

            return (T)result;
        }

        public void CloseAll(Action callback = null)
        {
            var views = new List<BaseUIView>(_openedViews.Values);
            _openedViews.Clear();

            _uiViewStack.Clear();

            foreach (var view in views)
                view.CloseSelf().Forget();

            callback?.Invoke();
        }

        private async UniTask ReopenFromStack(Type type, BaseUIViewContext context)
        {
            var config = _viewsConfig.Configs[type];

            if (config.IsCacheable
                && _cachedView.TryGetValue(type, out var cachedView)
                && _cachedCanvases.TryGetValue(type, out var cachedCanvas)
                && cachedView && cachedCanvas)
            {
                ApplySortingOrder(cachedCanvas, config);

                cachedView.gameObject.SetActive(true);

                _openedViews[type] = cachedView;

                cachedView.Initialize(context);

                _viewContexts[cachedView] = context;
                _viewToCanvas[cachedView] = cachedCanvas;

                ActiveView = cachedView;
                await cachedView.InitializeAsync();
                await cachedView.RenderAsync();

                SubscribeOnClose(cachedView, type);
                return;
            }

            var references = CreateViewCanvasSync(type);
            var view = (BaseUIView)await _objectProvider.GetAsync(type, config.Asset,
                references.Parent, config.Scope);
            view.Link(this, references);
            _openedViews[type] = view;

            view.Initialize(context);

            _viewContexts[view] = context;
            _viewToCanvas[view] = references.Canvas;

            if (config.Scope != Scope.Scene)
                Object.DontDestroyOnLoad(references.Canvas.gameObject);

            if (config.IsCacheable)
            {
                view.SetDestroyOnClose(false);
                _cachedView[type] = view;
                _cachedCanvases[type] = references.Canvas;
            }

            ActiveView = view;
            await view.InitializeAsync();

            if (references.CanvasGroup)
                references.CanvasGroup.alpha = 1;

            await view.RenderAsync();

            SubscribeOnClose(view, type);
        }

        private UIViewCanvasReferences CreateViewCanvasSync(Type type)
        {
            var canvas = _objectProvider.Get<Canvas>(_canvasAsset);
            canvas.enabled = false;
            UIViewAnimator overlayAnimator;
            Button overlayButton;
            var config = _viewsConfig.Configs[type];

            if (config.UseOverlay)
            {
                var overlay = _objectProvider.Get<Transform>(_overlayAsset,
                    canvas.transform, Scope.Application);

                overlay.SetAsFirstSibling();
                overlayAnimator = overlay.GetComponent<UIViewAnimator>();
                overlayButton = config.CloseByOverlayTap ? overlay.GetComponent<Button>() : null;
            }
            else
            {
                overlayAnimator = null;
                overlayButton = null;
            }

            var canvasObject = canvas.gameObject;

#if UNITY_EDITOR
            canvasObject.name = $"Canvas_{type.Name}";
#endif
            var viewParent = canvasObject.transform;

            if (!config.IgnoreSafeArea)
            {
                var safeArea = _objectProvider.Get<SafeAreaRect>(_safeAreaAsset, viewParent);
                viewParent = safeArea.transform;
            }

            var canvasGroup = canvasObject.GetComponent<CanvasGroup>();
            canvasGroup.alpha = 0;
            ApplySortingOrder(canvas, config);
            return new UIViewCanvasReferences(canvas, canvasGroup, viewParent, overlayAnimator, overlayButton);
        }

        private void ApplySortingOrder(Canvas canvas, UIViewConfig config)
        {
            if (!canvas)
                return;

            if (config.OverrideSortingOrder)
            {
                canvas.sortingOrder = config.SortingOrder;
                return;
            }

            int baseOrder = _viewsConfig.StartOrderValue;
            canvas.sortingOrder = baseOrder + config.Index;
        }

        private void SubscribeOnClose(BaseUIView view, Type type)
        {
            if (!_onCloseSubscribed.Add(view))
                return;

            view.OnClose.Subscribe(_ =>
            {
                _openedViews.Remove(type);
                var activeView = ActiveView;

                if (activeView == view && _uiViewStack.Count > 0 && !_suspendStackReopen)
                {
                    var (prevType, prevContext) = _uiViewStack.Pop();
                    UniTask.Void(async () => { await ReopenFromStack(prevType, prevContext); });
                }

                _viewContexts.Remove(view);

                if (_viewToCanvas.TryGetValue(view, out var canvas))
                {
                    bool keepCanvas = _cachedView.TryGetValue(type, out var cachedView)
                                      && ReferenceEquals(cachedView, view);

                    _viewToCanvas.Remove(view);

                    if (!keepCanvas && canvas)
                        Object.Destroy(canvas.gameObject);
                }

                OnViewClosed?.Invoke(view);

                if (activeView == view)
                    _activeViews.Remove(view);
            });
        }

        public void Dispose()
        {
            _uiViewQueue?.Dispose();
        }
    }
}