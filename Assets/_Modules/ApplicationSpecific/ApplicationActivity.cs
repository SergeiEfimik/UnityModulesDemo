using System;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

#if UNITY_ANDROID
using UnityEngine.Android;
#endif

namespace Modules.ApplicationSpecific
{
    public sealed class ApplicationActivity : MonoBehaviour, IApplicationActivity
    {
        private bool _isPaused;
        private bool _isFocused = true;

        public event Action OnFocusIn;
        public event Action OnFocusOut;
        public event Action OnQuit;

        public bool IsFocused => _isFocused && !_isPaused;

        public void Quit()
        {
#if UNITY_EDITOR
            EditorApplication.ExitPlaymode();
#endif
            Application.Quit();
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            bool prevFocused = IsFocused;
            _isFocused = hasFocus;
            bool newFocused = IsFocused;

            if (prevFocused == newFocused)
                return;

            if (newFocused)
                OnFocusIn?.Invoke();
            else
                OnFocusOut?.Invoke();
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            bool prevFocused = IsFocused;
            _isPaused = pauseStatus;
            bool newFocused = IsFocused;

            if (prevFocused == newFocused)
                return;

            if (newFocused)
                OnFocusIn?.Invoke();
            else
                OnFocusOut?.Invoke();
        }

        private void OnApplicationQuit()
        {
            OnQuit?.Invoke();
        }
    }
}