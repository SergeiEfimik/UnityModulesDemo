using System.Runtime.CompilerServices;
using UnityEngine.UI;

namespace Modules.Util.UnityUtil.Extensions
{
    public static class GraphicExtension
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void SetAlpha(this Graphic image, float alpha)
        {
            var color = image.color;
            color.a = alpha;
            image.color = color;
        }
    }
}