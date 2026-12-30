using System;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer;
#if !NOA_DEBUGGER
using UnityEngine.InputSystem.EnhancedTouch;
#endif

namespace Modules.Input
{
    public partial class InputService : IInputService
    {
        private readonly InputActions _actions = new();
        private readonly InputAction _point;

        private int _clickMask;

        [Inject]
        public InputService()
        {
            // PassThrough actions only fire 'performed' on every value change (press and release).
            // 'started' and 'canceled' are never fired for PassThrough.
            UIActions.Click.performed += OnUIClickPerformed;
            UIActions.RightClick.performed += OnUIRightClickPerformed;
            UIActions.MiddleClick.performed += OnUIMiddleClickPerformed;
            UIActions.Cancel.performed += OnUICancel;

            _point = UIActions.Point;

            _actions.Enable();
#if !NOA_DEBUGGER
            EnhancedTouchSupport.Disable();
#endif
        }

        public event Action UIAnyClickStarted;
        public event Action UIAllClickEnded;
        public event Action UIClickStarted;
        public event Action UIClickEnded;
        public event Action UIRightClickStarted;
        public event Action UIRightClickEnded;
        public event Action UIMiddleClickStarted;
        public event Action UIMiddleClickEnded;
        public event Action UICancel;

        public bool IsUIAnyClickPressed => ClickMask > 0;
        public bool IsUIClickPressed => UIActions.Click.IsPressed();
        public bool IsUIRightClickPressed => UIActions.RightClick.IsPressed();
        public bool IsUIMiddleClickPressed => UIActions.MiddleClick.IsPressed();
        public Vector2 UIPoint => _point.ReadValue<Vector2>();

        public Vector2 Navigate =>
#if UNITY_EDITOR
            CursorOnGameViewFactor *
#endif
            UIActions.Navigate.ReadValue<Vector2>();

        public Vector2 ScrollWheel =>
#if UNITY_EDITOR
            CursorOnGameViewFactor *
#endif
            UIActions.ScrollWheel.ReadValue<Vector2>();

        private InputActions.UIActions UIActions => _actions.UI;

#if UNITY_EDITOR
        private float CursorOnGameViewFactor
        {
            get
            {
                var uiPoint = UIPoint;
                return Convert.ToSingle(0 <= uiPoint.x && uiPoint.x <= Screen.width &&
                                        0 <= uiPoint.y && uiPoint.y <= Screen.height);
            }
        }
#endif

        private int ClickMask
        {
            get => _clickMask;
            set
            {
                if (value > 0 && _clickMask == 0)
                    UIAnyClickStarted?.Invoke();
                else if (value == 0 && _clickMask > 0)
                    UIAllClickEnded?.Invoke();

                _clickMask = value;
            }
        }

        private void OnUIClickPerformed(InputAction.CallbackContext context)
        {
            // PassThrough fires 'performed' on every value change.
            // For button bindings: value > 0 means press, value == 0 means release.

            if (context.ReadValue<float>() > 0f)
            {
                ClickMask |= 1 << 0;
                UIClickStarted?.Invoke();
            }
            else
            {
                ClickMask &= ~(1 << 0);
                UIClickEnded?.Invoke();
            }
        }

        private void OnUIRightClickPerformed(InputAction.CallbackContext context)
        {
            // PassThrough fires 'performed' on every value change.
            // For button bindings: value > 0 means press, value == 0 means release.

            if (context.ReadValue<float>() > 0f)
            {
                ClickMask |= 1 << 1;
                UIRightClickStarted?.Invoke();
            }
            else
            {
                ClickMask &= ~(1 << 1);
                UIRightClickEnded?.Invoke();
            }
        }

        private void OnUIMiddleClickPerformed(InputAction.CallbackContext context)
        {
            // PassThrough fires 'performed' on every value change.
            // For button bindings: value > 0 means press, value == 0 means release.

            if (context.ReadValue<float>() > 0f)
            {
                ClickMask |= 1 << 2;
                UIMiddleClickStarted?.Invoke();
            }
            else
            {
                ClickMask &= ~(1 << 2);
                UIMiddleClickEnded?.Invoke();
            }
        }

        private void OnUICancel(InputAction.CallbackContext obj) => UICancel?.Invoke();
    }
}