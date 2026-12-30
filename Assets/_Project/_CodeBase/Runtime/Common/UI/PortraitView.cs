using ChocDino.UIFX;
using UnityEngine;
using UnityEngine.UI;

namespace CodeBase.Runtime.Common.UI
{
    public sealed class PortraitView : MonoBehaviour
    {
        [SerializeField] private Image _portrait;
        [SerializeField] private Button _button;
        [SerializeField] private ColorAdjustFilter _imageColorAdjust;
        [SerializeField] private CanvasGroup _decorCanvasGroup;
    }
}