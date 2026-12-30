using System;
using System.Collections.Generic;
using System.Linq;

namespace Modules.Util.Pools
{
    public sealed class ObjectPool<T> where T : class, new()
    {
        // bool flag means it's used
        private readonly Dictionary<T, bool> _objects = new();

        public T GetObject()
        {
            var availableObject = _objects.FirstOrDefault(o => !o.Value).Key ?? new T();
            _objects[availableObject] = true;
            return availableObject;
        }

        public void ReturnObject(T usedObject)
        {
            _objects[usedObject] = false;
        }

        public bool TryReturnObject(T usedObject)
        {
            if (!_objects.ContainsKey(usedObject))
                return false;

            _objects[usedObject] = false;
            return true;
        }

        public void ApplyToAll(Action<T> action)
        {
            foreach (var key in _objects.Keys)
                action.Invoke(key);
        }
    }
}