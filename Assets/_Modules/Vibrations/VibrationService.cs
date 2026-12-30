#if UNITY_ANDROID || UNITY_IOS
#define MOBILE
#endif
using VContainer;
using VContainer.Unity;

namespace Modules.Vibrations
{
    public partial class VibrationService : IVibrationService, IInitializable
    {
        [Inject]
        public VibrationService() { }

        public void Initialize() { }
        public void PlayLightImpact() { }
        public void PlayForcedLightImpact() { }
        public void Stop() { }
    }
}