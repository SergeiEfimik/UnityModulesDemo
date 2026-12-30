namespace Modules.Util
{
    public struct WeightedElement<TKey, TWeight> where TWeight : struct
    {
        public TKey Key;
        public TWeight Weight;

        public void Deconstruct(out TKey key, out TWeight weight)
        {
            key = Key;
            weight = Weight;
        }
    }
}