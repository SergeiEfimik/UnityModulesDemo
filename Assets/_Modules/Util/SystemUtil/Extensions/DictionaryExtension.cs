using System;
using System.Collections.Generic;
using System.Linq;
using Modules.Util.Extensions;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Modules.Util.SystemUtil.Extensions
{
    public static class DictionaryExtension
    {
        public static KeyValuePair<TKey, TValue> GetRandom<TKey, TValue>(this Dictionary<TKey, TValue> dictionary) =>
            dictionary.ElementAt(dictionary.Count);

        public static TKey GetRandomKey<TKey, TValue>(this Dictionary<TKey, TValue> dictionary)
        {
            var keys = dictionary.Keys.ToList();
            return keys[Random.Range(0, dictionary.Count)];
        }

        public static TValue GetRandomValue<TKey, TValue>(this Dictionary<TKey, TValue> dictionary)
        {
            var values = dictionary.Values.ToList();
            return values[Random.Range(0, dictionary.Count)];
        }

        public static KeyValuePair<TKey, TValue> GetRandomByWeight<TKey, TValue>(
            this Dictionary<TKey, TValue> dictionary,
            Func<TValue, int> selector)
        {
            int totalWeight = dictionary.Sum(kvp => selector(kvp.Value));
            return dictionary.GetRandomByWeight(selector, totalWeight);
        }

        public static KeyValuePair<TKey, TValue> GetRandomByWeight<TKey, TValue>(
            this Dictionary<TKey, TValue> dictionary,
            Func<TValue, int> selector,
            int totalWeight)
        {
            var key = dictionary.GetRandomKeyByWeight(selector, totalWeight);
            return dictionary.First(e => e.Key.Equals(key));
        }

        public static TKey GetRandomKeyByWeight<TKey, TValue>(
            this Dictionary<TKey, TValue> dictionary,
            Func<TValue, int> selector)
        {
            int totalWeight = dictionary.Sum(kvp => selector(kvp.Value));
            return dictionary.GetRandomKeyByWeight(selector, totalWeight);
        }

        public static TKey GetRandomKeyByWeight<TKey, TValue>(
            this Dictionary<TKey, TValue> dictionary,
            Func<TValue, int> selector,
            int totalWeight)
        {
            var elements = dictionary.Select(kvp => new WeightedElement<TKey, int>
                {
                    Key = kvp.Key,
                    Weight = selector(kvp.Value)
                })
                .ToArray();
            return elements.GetRandomByWeight(totalWeight);
        }

        public static TValue GetRandomValueByWeight<TKey, TValue>(
            this Dictionary<TKey, TValue> dictionary,
            Func<TValue, int> selector)
        {
            int totalWeight = dictionary.Sum(kvp => selector(kvp.Value));
            return dictionary.GetRandomValueByWeight(selector, totalWeight);
        }

        public static TValue GetRandomValueByWeight<TKey, TValue>(
            this Dictionary<TKey, TValue> dictionary,
            Func<TValue, int> selector,
            int totalWeight)
        {
            var elements = dictionary.Select(kvp => new WeightedElement<TValue, int>
                {
                    Key = kvp.Value,
                    Weight = selector(kvp.Value)
                })
                .ToArray();
            return elements.GetRandomByWeight(totalWeight);
        }

        public static KeyValuePair<TKey, TValue> GetRandomByWeight100<TKey, TValue>(
            this Dictionary<TKey, TValue> dictionary,
            Func<TValue, int> selector)
        {
            int weightSum = dictionary.Sum(kvp => selector(kvp.Value));
            return dictionary.GetRandomByWeight100(selector, weightSum);
        }

        public static KeyValuePair<TKey, TValue> GetRandomByWeight100<TKey, TValue>(
            this Dictionary<TKey, TValue> dictionary,
            Func<TValue, int> selector,
            int totalWeight)
        {
            totalWeight = Mathf.Max(totalWeight, 100);
            return dictionary.GetRandomByWeight(selector, totalWeight);
        }

        public static TKey GetRandomKeyByWeight100<TKey, TValue>(
            this Dictionary<TKey, TValue> dictionary,
            Func<TValue, int> selector)
        {
            int totalWeight = dictionary.Sum(kvp => selector(kvp.Value));
            return dictionary.GetRandomKeyByWeight100(selector, totalWeight);
        }

        public static TKey GetRandomKeyByWeight100<TKey, TValue>(
            this Dictionary<TKey, TValue> dictionary,
            Func<TValue, int> selector,
            int totalWeight)
        {
            totalWeight = Mathf.Max(totalWeight, 100);
            return dictionary.GetRandomKeyByWeight(selector, totalWeight);
        }

        public static TValue GetRandomValueByWeight100<TKey, TValue>(
            this Dictionary<TKey, TValue> dictionary,
            Func<TValue, int> selector)
        {
            int totalWeight = dictionary.Sum(kvp => selector(kvp.Value));
            return dictionary.GetRandomValueByWeight100(selector, totalWeight);
        }

        public static TValue GetRandomValueByWeight100<TKey, TValue>(
            this Dictionary<TKey, TValue> dictionary,
            Func<TValue, int> selector,
            int totalWeight)
        {
            totalWeight = Mathf.Max(totalWeight, 100);
            return dictionary.GetRandomValueByWeight(selector, totalWeight);
        }

#if UNITY_EDITOR
        public static void FillElements<TKey, TValue>(this Dictionary<TKey, TValue> dictionary)
            where TKey : Enum
            where TValue : new()
        {
            var possibleElements = EnumExtension.GetValuableList<TKey>();

            var removedObjects = dictionary.Keys
                .Where(i => !possibleElements.Contains(i)).ToList();

            foreach (var removedObject in removedObjects)
                dictionary.Remove(removedObject);

            foreach (var possibleValue in possibleElements)
            {
                if (!dictionary.ContainsKey(possibleValue))
                    dictionary.Add(possibleValue, new TValue());
            }
        }

        public static bool ValidateCount<TKey, TValue>(this Dictionary<TKey, TValue> dictionary) where TKey : Enum
        {
            var possibleElements = EnumExtension.GetValuableList<TKey>();
            return possibleElements.Count == dictionary.Count;
        }
#endif
    }
}