using System.Runtime.CompilerServices;
using UnityEngine;

namespace Modules.Util.UnityUtil.Extensions
{
    public static class CanvasExtension
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Transform GetSafeAreaTransform(this Canvas canvas) =>
            canvas.transform.GetChild(0);
    }
}