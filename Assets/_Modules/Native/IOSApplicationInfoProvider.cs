using System;
using Modules.Tools.Debug;
using UnityEngine;

namespace Modules.Native
{
    public sealed class IOSApplicationInfoProvider : IApplicationInfoProvider
    {
#if UNITY_EDITOR || UNITY_IOS
        public DateTime InstallTime => DateTime.UtcNow;
        public DateTime UpdateTime => DateTime.UtcNow;
        public bool IsTrackingEnabled { get; private set; }
        public string AdvertisingId { get; private set; } = "undefined";

        public void RequestAdvertisingId()
        {
            Application.RequestAdvertisingIdentifierAsync((id, tracking, error) =>
            {
                AdvertisingId = id;
                IsTrackingEnabled = tracking;

                if (string.IsNullOrEmpty(error))
                    this.LogException(new Exception(error));

                this.Log($"Advertising ID: {AdvertisingId}, Tracking Enabled: {IsTrackingEnabled}");
            });
        }
#endif
    }
}