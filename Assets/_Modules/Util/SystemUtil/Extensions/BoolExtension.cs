using System.Runtime.CompilerServices;
using UnityEngine;

namespace Modules.Util.SystemUtil.Extensions
{
    public static class BoolExtension
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool GetRandom() =>
            Random.Range(0, 2) == 1;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float ToFloat(this bool value) =>
            value ? 1f : 0f;
    }
}