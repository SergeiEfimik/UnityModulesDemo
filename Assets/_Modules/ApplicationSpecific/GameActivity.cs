using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Modules.ApplicationSpecific
{
    public sealed class GameActivity : IGameActivity, IInitializable
    {
        private ThreadPriority _gameThreadPriority;
        private int _loadTimeSlice;
        private int _gameTimeSlice;

        [Inject]
        public GameActivity() { }

        public void ConfigureForSceneLoad()
        {
            Application.backgroundLoadingPriority = ThreadPriority.High;
            QualitySettings.asyncUploadTimeSlice = _loadTimeSlice;
        }

        public void ConfigureForGameplay()
        {
            Application.backgroundLoadingPriority = _gameThreadPriority;
            QualitySettings.asyncUploadTimeSlice = _gameTimeSlice;
        }

        public void Initialize()
        {
            new GameActivitySetup().Setup();

            _loadTimeSlice = Application.targetFrameRate > 60 ? 8 : 16;
            _gameTimeSlice = Application.targetFrameRate >= 60 ? 1 : 4;
            _gameThreadPriority = Application.targetFrameRate >= 60 ? ThreadPriority.Low : ThreadPriority.BelowNormal;
        }
    }
}