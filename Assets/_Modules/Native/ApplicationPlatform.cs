using System;

namespace Modules.Native
{
    [Flags]
    public enum ApplicationPlatform
    {
        Unknown = 0,
        Editor = 1 << 1,
        Desktop = 1 << 2,
        Android = 1 << 3,
        iOS = 1 << 4,
        WebGL = 1 << 5,
    }
}