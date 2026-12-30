using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;

namespace Modules.Util.SystemUtil.Extensions
{
    public static partial class IntExtension
    {
        [AutoStaticsCleanup]
        private static readonly Dictionary<int, string> CachedStrings = new();

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string ToStringCached(this int value)
        {
            if (CachedStrings.TryGetValue(value, out string result))
                return result;

            string cachedString = value.ToString();
            CachedStrings[value] = cachedString;
            return cachedString;
        }
    }
}