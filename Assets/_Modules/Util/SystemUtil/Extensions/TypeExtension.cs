using System;
using System.Runtime.CompilerServices;

namespace Modules.Util.SystemUtil.Extensions
{
    public static class TypeExtension
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool Implements<T>(this Type type) =>
            typeof(T).IsAssignableFrom(type);
    }
}