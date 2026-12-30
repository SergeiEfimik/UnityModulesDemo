using System.Runtime.CompilerServices;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Modules.Util.UnityUtil.Extensions
{
    public static class UnityObjectExtension
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Destroy(this Object obj) =>
            Object.Destroy(obj);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void DestroyImmediate(this Object obj) =>
            Object.DestroyImmediate(obj);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void NormalizeName(this Object obj)
        {
#if UNITY_EDITOR
            obj.name = obj.name.Replace("(Clone)", string.Empty);
#endif
        }

#if UNITY_EDITOR
        /// <summary>
        /// <b>Usage restriction</b>: don't use for prefabs in OnValidate method
        /// </summary>
        public static void UpdateAsset(this Object obj)
        {
            EditorUtility.SetDirty(obj);
            AssetDatabase.SaveAssetIfDirty(obj);
        }

        public static void SetDirty(this Object obj) => EditorUtility.SetDirty(obj);

        public static bool TryFindConfig<T>(out T config) where T : ScriptableObject
        {
            string assetType = typeof(T).Name;
            string[] configs = AssetDatabase.FindAssets($"t:{assetType}");

            if (configs.Length == 0)
            {
                Debug.LogWarning($"Can't find any [{assetType}] config.");
                config = null;
                return false;
            }

            if (configs.Length > 1)
                Debug.LogWarning($"More than one config [{assetType}] found. Please use only one config.");

            string path = AssetDatabase.GUIDToAssetPath(configs[0]);
            config = AssetDatabase.LoadAssetAtPath<T>(path);
            return true;
        }
#endif
    }
}