using System.Runtime.CompilerServices;
using UnityEngine;

namespace Modules.Util.UnityUtil.Extensions
{
    public static class Vector2Extension
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float GetRandom(this Vector2 range) =>
            Random.Range(range.x, range.y);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float GetAverage(this Vector2 range) =>
            (range.x + range.y) / 2;
    }
}