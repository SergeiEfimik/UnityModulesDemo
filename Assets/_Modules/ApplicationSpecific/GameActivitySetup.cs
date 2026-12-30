using System;
using Modules.Tools.Debug;
using UnityEngine;
using UnityEngine.Rendering;

namespace Modules.ApplicationSpecific
{
    public sealed class GameActivitySetup
    {
        public void Setup()
        {
            DisableUrpRenderDebugger();
            SetTargetFrameRateAndFixedDeltaTime();
            DontTurnOffScreen();
            DisableUnityDeveloperConsole();
        }

        private void DisableUrpRenderDebugger()
        {
            DebugManager.instance.enableRuntimeUI = false;
        }

        private void SetTargetFrameRateAndFixedDeltaTime()
        {
            Application.targetFrameRate = (int)Math.Round(Screen.currentResolution.refreshRateRatio.value,
                MidpointRounding.AwayFromZero);
            Time.fixedDeltaTime = Application.targetFrameRate < 30 ? 0.04f : 0.02f;

            this.Log($"Set target frame rate to [{Application.targetFrameRate}], " +
                     $"fixed delta time: [{Time.fixedDeltaTime}]");
        }

        private void DontTurnOffScreen()
        {
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }

        private void DisableUnityDeveloperConsole()
        {
            Debug.developerConsoleVisible = false;
            Debug.developerConsoleEnabled = false;
        }
    }
}