using System.Runtime.CompilerServices;
using UnityEngine;

namespace Modules.Util.UnityUtil.Extensions
{
    public static class ColorExtension
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Color WithAlpha0(this Color color) =>
            color.WithAlpha(0);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Color WithAlpha1(this Color color) =>
            color.WithAlpha(1);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Color WithAlpha(this Color color, float alpha) =>
            new(color.r, color.g, color.b, alpha);
    }
}