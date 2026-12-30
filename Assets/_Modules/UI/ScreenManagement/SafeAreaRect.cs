using Modules.AssetManagement.Objects;
using UnityEngine;

namespace Modules.UI.ScreenManagement
{
    public sealed class SafeAreaRect : MonoBehaviourAsset, ISafeAreaRect
    {
        [SerializeField] private RectTransform _rectTransform;

        public void UpdateRect(Vector4 screenData, float bannerHeight)
        {
            _rectTransform.anchorMin = new Vector2(screenData.x, screenData.y);
            _rectTransform.anchorMax = new Vector2(screenData.z, screenData.w);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            ScreenService.RemoveRect(this);
        }

        private void Awake()
        {
            ScreenService.AddRect(this);
            ScreenService.UpdateRect(this);
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            _rectTransform ??= GetComponent<RectTransform>();
        }
#endif
    }
}