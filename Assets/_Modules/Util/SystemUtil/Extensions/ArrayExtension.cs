using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Modules.Util.SystemUtil.Extensions
{
    public static class ArrayExtension
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T GetRandom<T>(this T[] array) =>
            array[Random.Range(0, array.Length)];

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsDifferent<T>(this T[] array1, T[] array2) =>
            !array1.IsEquivalent(array2);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsEquivalent<T>(this T[] array1, T[] array2)
        {
            if (array1 == array2)
                return true;

            if (array1 == null || array2 == null || array1.Length != array2.Length)
                return false;

            var counts = new Dictionary<T, int>();

            foreach (var item in array1)
                counts[item] = counts.TryGetValue(item, out int count) ? count + 1 : 1;

            foreach (var item in array2)
            {
                if (!counts.TryGetValue(item, out int count) || count == 0)
                    return false;

                counts[item] = count - 1;
            }

            return true;
        }
    }
}