using Modules.Animations;
using UnityEngine;
using UnityEngine.UI;

namespace Modules.UI.UIViewSystem.Management
{
    public sealed class UIViewCanvasReferences
    {
        public readonly Canvas Canvas;
        public readonly CanvasGroup CanvasGroup;
        public readonly Transform Parent;
        public readonly UIViewAnimator OverlayAnimator;
        public readonly Button OverlayButton;

        public UIViewCanvasReferences(
            Canvas canvas,
            CanvasGroup canvasGroup,
            Transform parent,
            UIViewAnimator overlayAnimator,
            Button overlayButton)
        {
            Canvas = canvas;
            CanvasGroup = canvasGroup;
            Parent = parent;
            OverlayAnimator = overlayAnimator;
            OverlayButton = overlayButton;
        }
    }
}