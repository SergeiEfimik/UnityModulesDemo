using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Modules.Tools.Debug;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Modules.UI.ScreenManagement
{
    [AutoStaticsCleanup]
    public static partial class ScreenService
    {
        private static readonly HashSet<ISafeAreaRect> SafeAreaRects = new();
        private static readonly HashSet<IFullScreenRect> FullScreenRects = new();

        private static float _screenRatioMin;

        private static Vector4 _screenData;
        private static Vector4 _offsetData;
        private static bool _isInitialized;

        public static float ScreenWidth { get; private set; }
        public static float ScreenHeight { get; private set; }

        public static float BottomOffset => _offsetData.y;
        public static float TopOffset => _offsetData.w;
        public static float RightOffset => _offsetData.z;
        public static float LeftOffset => _offsetData.x;
        public static float ScreenScaleFactor { get; private set; }
        public static float BottomBannerHeight { get; private set; }

        public static float BottomOffsetScaled => _offsetData.y / ScreenScaleFactor;
        public static float TopOffsetScaled => _offsetData.w / ScreenScaleFactor;
        public static float RightOffsetScaled => _offsetData.z / ScreenScaleFactor;
        public static float LeftOffsetScaled => _offsetData.x / ScreenScaleFactor;

        public static async UniTask Initialize(Canvas referenceCanvas, float screenRatioMin)
        {
            _screenRatioMin = screenRatioMin;
            await UniTask.NextFrame();
            PrepareSafeArea();
            ScreenScaleFactor = referenceCanvas.transform.localScale.x;
            UpdateRects();
            _isInitialized = true;
        }

        public static void AddRect(ISafeAreaRect rect)
        {
            SafeAreaRects.Add(rect);
        }

        public static void RemoveRect(ISafeAreaRect rect)
        {
            SafeAreaRects.Remove(rect);
        }

        public static void UpdateRect(ISafeAreaRect rect)
        {
            if (_isInitialized)
                rect.UpdateRect(_screenData, BottomBannerHeight);
        }

        public static void AddRect(IFullScreenRect rect)
        {
            FullScreenRects.Add(rect);
        }

        public static void RemoveRect(IFullScreenRect rect)
        {
            FullScreenRects.Remove(rect);
        }

        public static void UpdateRect(IFullScreenRect rect)
        {
            if (_isInitialized)
                rect.UpdateRect();
        }

        public static void UpdateRects()
        {
            foreach (var rect in SafeAreaRects)
                rect.UpdateRect(_screenData, BottomBannerHeight);

            foreach (var rect in FullScreenRects)
                rect.UpdateRect();
        }

        private static void PrepareSafeArea()
        {
            ScreenHeight = Screen.height;
            ScreenWidth = Screen.width;

            var safeArea = Screen.safeArea;
            float limitedWidth = safeArea.height / _screenRatioMin;

            if (safeArea.width > limitedWidth)
            {
                safeArea.x += (safeArea.width - limitedWidth) * 0.5f;
                safeArea.width = limitedWidth;
            }

            var anchorMin = safeArea.position;
            var anchorMax = anchorMin + safeArea.size;
            anchorMin.x /= ScreenWidth;
            anchorMin.y /= ScreenHeight;
            anchorMax.x /= ScreenWidth;
            anchorMax.y /= ScreenHeight;

            _screenData = new Vector4(anchorMin.x, anchorMin.y, anchorMax.x, anchorMax.y);
            _offsetData = new Vector4(safeArea.x, safeArea.y,
                ScreenWidth - safeArea.width - safeArea.x,
                ScreenHeight - safeArea.height - safeArea.y);

            BottomBannerHeight = 0f;

            DDebug.Log(nameof(ScreenService), $"Screen loaded with data {_screenData} and offset {_offsetData}" +
                                              $" with banner {BottomBannerHeight}");
        }
    }
}