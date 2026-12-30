using System.Runtime.CompilerServices;
using UnityEngine;

namespace Modules.Util.UnityUtil.Extensions
{
    public static class ComponentExtension
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Transform GetParent(this Component component) =>
            component.transform.parent;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void SetParent(this Component component, Transform parent) =>
            component.transform.SetParent(parent);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void SetSiblingIndex(this Component component, int index) =>
            component.transform.SetSiblingIndex(index);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void SetAsFirstSibling(this Component component) =>
            component.transform.SetAsFirstSibling();

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void SetAsLastSibling(this Component component) =>
            component.transform.SetAsLastSibling();

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void SetActive(this Component component, bool value) =>
            component.gameObject.SetActive(value);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T AddComponent<T>(this Component component) where T : Component =>
            component.gameObject.AddComponent<T>();

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static GameObject GetParentObject(this Component component) =>
            component.transform.parent.gameObject;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T GetParentComponent<T>(this Component component) where T : Component =>
            component.transform.parent.GetComponent<T>();

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool TryGetComponentInParent<T>(this Component component, out T result) where T : Component
        {
            result = component.GetComponentInParent<T>();
            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void EnableObject(this Component component) =>
            component.SetActive(true);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void DisableObject(this Component component) =>
            component.SetActive(false);
    }
}