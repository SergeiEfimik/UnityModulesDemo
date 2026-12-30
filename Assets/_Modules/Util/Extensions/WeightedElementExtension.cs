using UnityEngine;

namespace Modules.Util.Extensions
{
    public static class WeightedElementExtension
    {
        public static T GetRandomByWeight<T>(this WeightedElement<T, int>[] collection, int totalWeight)
        {
            int randomWeight = Random.Range(1, totalWeight + 1);

            for (int i = collection.Length - 1; i >= 0; i--)
            {
                int itemWeight = collection[i].Weight;
                totalWeight -= itemWeight;

                if (totalWeight >= randomWeight)
                    continue;

                return collection[i].Key;
            }

            return default;
        }
    }
}