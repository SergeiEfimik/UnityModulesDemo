using Cysharp.Threading.Tasks;
using Modules.AssetManagement.Catalogs;
using Modules.AssetManagement.Objects;
using Modules.CameraControl;
using Modules.UI.ApplicationBorder.Views;
using Modules.UI.UIViewSystem.Management;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Modules.UI.ScreenManagement
{
    public sealed class ScreenBuilder
    {
        private readonly IAssetCatalogProvider _catalogProvider;
        private readonly IObjectProvider _objectProvider;
        private readonly IUIService _uiService;
        private readonly ICameraService _cameraService;

        public ScreenBuilder(
            IAssetCatalogProvider catalogProvider,
            IObjectProvider objectProvider,
            IUIService uiService,
            ICameraService cameraService)
        {
            _catalogProvider = catalogProvider;
            _objectProvider = objectProvider;
            _uiService = uiService;
            _cameraService = cameraService;
        }

        public async UniTask Build(float screenRatioMin)
        {
            var catalog = _catalogProvider.Get<BaseAssetCatalog>();
            var eventSystem =
                await _objectProvider.GetAsync<EventSystem, EventSystemAsset>(catalog, addToDontDestroyOnLoad: true);
            var applicationBorder = await _uiService.OpenAsync<ApplicationBorderView>();
            var referenceCanvas = applicationBorder.Canvas;
#if UNITY_EDITOR
            referenceCanvas.name += $" (reference for {nameof(ScreenService)})";
#endif
            await ScreenService.Initialize(referenceCanvas, screenRatioMin);
            applicationBorder.Resize(ScreenService.LeftOffsetScaled, ScreenService.RightOffsetScaled);

            var camera = await _objectProvider.GetAsync<Camera, CameraAsset>(catalog, addToDontDestroyOnLoad: true);
            _cameraService.Init(camera, eventSystem);
        }
    }
}