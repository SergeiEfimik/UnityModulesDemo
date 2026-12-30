using System.Runtime.CompilerServices;
using UnityEngine;

namespace Modules.Util.UnityUtil.Extensions
{
    public static class LayerMaskExtension
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int ToLayer(this LayerMask mask)
        {
            int bitMask = mask.value;

            if (bitMask == 0)
                return 0;

            int layerNumber = -1;

            while (bitMask > 0)
            {
                bitMask >>= 1;
                layerNumber++;
            }

            return layerNumber;
        }
    }
}