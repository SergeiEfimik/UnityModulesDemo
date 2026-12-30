using UnityEngine;

namespace Modules.Native
{
    public sealed class DeviceTypeChecker
    {
        public static bool IsTablet =>
            GetDeviceType() == DeviceType.Tablet;

        public static DeviceType GetDeviceType()
        {
#if UNITY_ANDROID
            float aspectRatio = (float)Mathf.Max(Screen.width, Screen.height) /
                                Mathf.Min(Screen.width, Screen.height);
            bool isTablet = DeviceDiagonalSizeInInches() > 6.5f && aspectRatio < 2f;

            return isTablet ? DeviceType.Tablet : DeviceType.Phone;
#elif UNITY_IOS
            bool deviceIsIpad = UnityEngine.iOS.Device.generation.ToString().Contains("iPad");

            if (deviceIsIpad)
                return DeviceType.Tablet;

            // bool deviceIsIphone = UnityEngine.iOS.Device.generation.ToString().Contains("iPhone");
            return DeviceType.Phone;
#elif UNITY_STANDALONE
            return DeviceType.Desktop;
#elif UNITY_WEBGL
            return DeviceType.Web;
#endif
        }

        private static float DeviceDiagonalSizeInInches()
        {
            float screenWidth = Screen.width / Screen.dpi;
            float screenHeight = Screen.height / Screen.dpi;
            float diagonalInches = Mathf.Sqrt(Mathf.Pow(screenWidth, 2) + Mathf.Pow(screenHeight, 2));

            return diagonalInches;
        }
    }
}