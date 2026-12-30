using System;
using Modules.Tools.Debug;
#if UNITY_ANDROID
using UnityEngine;
#endif

namespace Modules.Native
{
    public sealed class AndroidApplicationInfoProvider : IApplicationInfoProvider
    {
#if UNITY_EDITOR|| UNITY_ANDROID
        public DateTime InstallTime => DateTime.UtcNow;
        public DateTime UpdateTime => DateTime.UtcNow;
        public bool IsTrackingEnabled { get; private set; }
        public string AdvertisingId { get; private set; } = "undefined";

        public void RequestAdvertisingId()
        {
            try
            {
#if UNITY_ANDROID
                var up = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                var currentActivity = up.GetStatic<AndroidJavaObject>("currentActivity");
                var client = new AndroidJavaClass("com.google.android.gms.ads.identifier.AdvertisingIdClient");
                var adInfo = client.CallStatic<AndroidJavaObject>("getAdvertisingIdInfo", currentActivity);

                AdvertisingId = adInfo.Call<string>("getId");
#endif
                IsTrackingEnabled = true;
            }
            catch (Exception e)
            {
                AdvertisingId = "";
                this.LogException(e);
            }

            this.Log($"Advertising ID: {AdvertisingId}, Tracking Enabled: {IsTrackingEnabled}");
        }
#endif
    }
}