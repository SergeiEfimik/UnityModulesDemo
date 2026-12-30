using Modules.UI.UIViewSystem.Base;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Modules.UI.ApplicationBorder.Views
{
    public sealed class ApplicationBorderView : BaseUIView
    {
        [SerializeField] private RectTransform _left;
        [SerializeField] private RectTransform _right;

        [Button]
        public void Resize(float left, float right)
        {
            _left.sizeDelta = new Vector2(left, _left.sizeDelta.y);
            _right.sizeDelta = new Vector2(right, _right.sizeDelta.y);
        }
    }
}