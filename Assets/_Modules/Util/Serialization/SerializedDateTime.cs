using System;
using UnityEngine;

namespace Modules.Util.Serialization
{
    [Serializable]
    public struct SerializedDateTime
#if UNITY_EDITOR
        : ISerializationCallbackReceiver
#endif
    {
        [SerializeField, HideInInspector] private long _value;

        private DateTime _dateTime;


        public static implicit operator DateTime(SerializedDateTime dateTime)
        {
#if !UNITY_EDITOR
            if (dateTime._dateTime == default)
                dateTime._dateTime = DateTime.FromBinary(dateTime._value);
#endif
            return dateTime._dateTime;
        }

#if UNITY_EDITOR
        public SerializedDateTime(DateTime dateTime)
        {
            _dateTime = dateTime;
            _value = dateTime.ToBinary();
        }

        public void OnBeforeSerialize() => _value = _dateTime.ToBinary();
        public void OnAfterDeserialize() => _dateTime = DateTime.FromBinary(_value);

        public static implicit operator SerializedDateTime(DateTime dateTime) => new(dateTime);
#endif
    }
}