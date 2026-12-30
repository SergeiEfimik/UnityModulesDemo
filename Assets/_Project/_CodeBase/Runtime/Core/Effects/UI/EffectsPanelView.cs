using Modules.UI.UIViewSystem.Base;
using UnityEngine;
using UnityEngine.UI;

namespace CodeBase.Runtime.Core.Effects.UI
{
    public sealed class EffectsPanelView : BaseUIView
    {
        [SerializeField] private RectTransform _panel;
        [SerializeField] private VerticalLayoutGroup _layoutGroup;
    }
}