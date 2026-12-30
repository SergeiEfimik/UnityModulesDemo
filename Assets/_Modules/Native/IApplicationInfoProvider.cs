using System;

namespace Modules.Native
{
    public interface IApplicationInfoProvider
    {
#if UNITY_EDITOR || UNITY_ANDROID || UNITY_IOS
        DateTime InstallTime { get; }
        DateTime UpdateTime { get; }
        bool IsTrackingEnabled { get; }
        string AdvertisingId { get; }
        void RequestAdvertisingId();
#endif
    }
}