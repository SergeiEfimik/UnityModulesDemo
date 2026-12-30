using Modules.Tools.Debug;
using Modules.Util.UnityUtil.Extensions;
using UnityEngine;

namespace Modules.UI.ScreenManagement
{
    public sealed class FullScreenRect : MonoBehaviour, IFullScreenRect
    {
        [SerializeField] private RectTransform _rectTransform;

        private RectTransform _parentCanvasTransform;

        private RectTransform ParentCanvasTransform =>
            _parentCanvasTransform ??= GetComponentInParent<Canvas>().GetComponent<RectTransform>();

        public void UpdateRect()
        {
            var defaultVector = new Vector2(0.5f, 0.5f);
            _rectTransform.anchorMin = defaultVector;
            _rectTransform.anchorMax = defaultVector;
            _rectTransform.pivot = defaultVector;
            var rectSize = ParentCanvasTransform.rect.size;
            _rectTransform.sizeDelta = new Vector2(rectSize.x, rectSize.y);
            _rectTransform.anchoredPosition = new Vector2(
                (ScreenService.RightOffsetScaled - ScreenService.LeftOffsetScaled) * 0.5f,
                (ScreenService.TopOffsetScaled - ScreenService.BottomOffsetScaled) * 0.5f);
        }

        private void Awake()
        {
            ScreenService.AddRect(this);
            ScreenService.UpdateRect(this);
        }

        private void Start()
        {
            var canvasRectTransform = GetComponentInParent<Canvas>()?.GetComponent<RectTransform>();

            if (canvasRectTransform) { }
            else
            {
                this.LogError($"Can't find Canvas on parent of game object '{transform.GetPath()}'", transform);
            }

            Destroy(this);
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (_rectTransform)
                return;

            _rectTransform = GetComponent<RectTransform>();
            this.SetDirty();
        }
#endif
    }
}