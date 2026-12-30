using System.Runtime.CompilerServices;
using TMPro;

namespace Modules.Util.UnityUtil.Extensions
{
    // ReSharper disable once InconsistentNaming
    public static class TMP_TextExtension
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void SetAlpha0(this TMP_Text text) =>
            text.SetAlpha(0f);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void SetAlpha1(this TMP_Text text) =>
            text.SetAlpha(1f);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void SetAlpha(this TMP_Text text, float alpha) =>
            text.color = text.color.WithAlpha(alpha);
    }
}