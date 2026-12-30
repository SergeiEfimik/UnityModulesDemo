using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Modules.Util.Extensions;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Modules.Util.SystemUtil.Extensions
{
    public static class ListExtension
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T GetRandom<T>(this List<T> list) =>
            list[Random.Range(0, list.Count)];

        public static T GetRandomByWeight<T>(this List<T> list, Func<T, int> selector)
        {
            int totalWeight = list.Sum(selector);
            return list.GetRandomByWeight(selector, totalWeight);
        }

        public static T GetRandomByWeight<T>(this List<T> list, Func<T, int> selector, int totalWeight)
        {
            var elements = list.Select(e => new WeightedElement<T, int>
                {
                    Key = e,
                    Weight = selector(e)
                })
                .ToArray();
            return elements.GetRandomByWeight(totalWeight);
        }

        public static T GetRandomByWeight100<T>(this List<T> list, Func<T, int> selector)
        {
            int totalWeight = list.Sum(selector);
            return list.GetRandomByWeight100(selector, totalWeight);
        }

        public static T GetRandomByWeight100<T>(this List<T> list, Func<T, int> selector, int totalWeight)
        {
            totalWeight = Mathf.Max(totalWeight, 100);
            return list.GetRandomByWeight(selector, totalWeight);
        }
    }
}