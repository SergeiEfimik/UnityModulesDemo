namespace Modules.Vibrations
{
    public partial interface IVibrationService
    {
        public void PlayLightImpact();
        public void PlayForcedLightImpact();
        public void Stop();
    }
}