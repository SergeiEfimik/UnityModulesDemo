using System;
using System.Collections;
using System.Collections.Generic;
using Modules.Util.SystemUtil.Extensions;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Modules.Util.Serialization
{
    [Serializable]
    public abstract class SerializeReferenceListWrapper<T> : IEnumerable<T>
    {
        [HideLabel, InlineProperty]
        [SerializeReference] private List<T> _list;

        protected SerializeReferenceListWrapper()
        {
            _list = new List<T>();
        }

        protected SerializeReferenceListWrapper(int capacity)
        {
            _list = new List<T>(capacity);
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public int Count => _list.Count;

        public T this[int index]
        {
            get => _list[index];
            set => _list[index] = value;
        }

        public IEnumerator<T> GetEnumerator() => _list.GetEnumerator();

        public void Add(T value) => _list.Add(value);
        public T GetRandom() => _list.GetRandom();

        public static implicit operator List<T>(SerializeReferenceListWrapper<T> wrapper) => wrapper?._list;
    }
}