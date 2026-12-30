#if UNITY_EDITOR
using System;

namespace Modules.Native
{
    public sealed class EditorApplicationInfoProvider : IApplicationInfoProvider
    {
        public DateTime InstallTime => DateTime.UtcNow;
        public DateTime UpdateTime => DateTime.UtcNow;
        public string AdvertisingId => "undefined";
        public bool IsTrackingEnabled => false;
        public void RequestAdvertisingId() { }
    }
}
#endif