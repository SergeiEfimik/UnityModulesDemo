using System.Runtime.CompilerServices;
using UnityEngine;
#if UNITY_EDITOR
using System.Reflection;
#endif

namespace Modules.Util.SystemUtil.Extensions
{
    public static class SystemObjectExtension
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string ToJson(this object obj) =>
            JsonUtility.ToJson(obj);

#if UNITY_EDITOR
        public static T GetField<T>(this object obj, string name)
        {
            if (obj.TryGetField(name, out var field))
                return (T)field.GetValue(obj);

            return default;
        }

        public static void SetField<T>(this object obj, string name, T value)
        {
            if (obj.TryGetField(name, out var field))
                field.SetValue(obj, value);
        }

        private static bool TryGetField(this object obj, string name, out FieldInfo value)
        {
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            var type = obj.GetType();
            value = type.GetField(name, flags);

            if (value != null)
                return true;

            Debug.LogError($"Failed to find field [{name}] in [{type.FullName}]");
            return false;
        }
#endif
    }
}