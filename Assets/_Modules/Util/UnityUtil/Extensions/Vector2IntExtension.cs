using System.Runtime.CompilerServices;
using UnityEngine;

namespace Modules.Util.UnityUtil.Extensions
{
    public static class Vector2IntExtension
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int GetRandom(this Vector2Int range) =>
            Random.Range(range.x, range.y + 1);
    }
}