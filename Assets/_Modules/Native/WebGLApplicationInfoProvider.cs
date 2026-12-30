using System;

namespace Modules.Native
{
    public sealed class WebGLApplicationInfoProvider : IApplicationInfoProvider
    {
#if UNITY_EDITOR
        public DateTime InstallTime => DateTime.UtcNow;
        public DateTime UpdateTime => DateTime.UtcNow;
        public string AdvertisingId => "undefined";
        public bool IsTrackingEnabled => false;
        public void RequestAdvertisingId() { }
#endif
    }
}