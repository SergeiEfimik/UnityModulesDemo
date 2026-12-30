using System;
using UnityEngine;

namespace Modules.Util.Serialization
{
    [Serializable]
    public sealed class SerializedType
#if UNITY_EDITOR
        : ISerializationCallbackReceiver
#endif
    {
        [SerializeField, HideInInspector] private string _name;

        private Type _type;

        public static implicit operator Type(SerializedType type)
        {
#if !UNITY_EDITOR
            type._type ??= Type.GetType(type._name);
#endif
            return type._type;
        }

#if UNITY_EDITOR
        public SerializedType(Type type)
        {
            _type = type;
            _name = _type == null
                ? string.Empty
                : _type.AssemblyQualifiedName;
        }

        public void OnBeforeSerialize() =>
            _name = _type == null
                ? string.Empty
                : _type.AssemblyQualifiedName;

        public void OnAfterDeserialize() =>
            _type = string.IsNullOrEmpty(_name)
                ? null
                : Type.GetType(_name);

        public static implicit operator SerializedType(Type type) => new(type);
#endif
    }
}