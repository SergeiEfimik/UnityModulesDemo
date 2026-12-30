using UnityEditor;
using UnityEngine;

namespace Modules.Tools.Editor
{
    public static class TransformOverrides
    {
        // Properties shown in the Inspector for Transform.
        // Hidden helpers like m_RootOrder and m_LocalEulerAnglesHint are intentionally omitted.
        private static readonly string[] TransformProperties =
        {
            "m_LocalPosition",
            "m_LocalRotation",
            "m_LocalScale",
            // "m_ConstrainProportionsScale", // add if you want to revert the checkbox too
        };

        // Same as Transform plus the RectTransform‑specific fields:
        // Pos X/Y (m_AnchoredPosition), Pos Z (part of m_LocalPosition),
        // Width/Height (m_SizeDelta), Anchors (min/max), Pivot.
        private static readonly string[] RectTransformProperties =
        {
            "m_LocalPosition",
            "m_LocalRotation",
            "m_LocalScale",
            "m_AnchorMin",
            "m_AnchorMax",
            "m_AnchoredPosition",
            "m_SizeDelta",
            "m_Pivot",
            // "m_ConstrainProportionsScale",
        };

        public static void Revert(Transform transform) =>
            Revert(transform, TransformProperties);

        public static void Revert(RectTransform transform) =>
            Revert(transform, RectTransformProperties);

        public static bool HasAny(Transform transform) =>
            HasAnyOverrideOf(transform, TransformProperties);

        public static bool HasAny(RectTransform transform) =>
            HasAnyOverrideOf(transform, RectTransformProperties);

        private static void Revert(Object obj, string[] properties)
        {
            if (!TryGetSerializedObject(obj, out var serializedObject))
                return;

            try
            {
                foreach (string propertyPath in properties)
                {
                    var property = serializedObject.FindProperty(propertyPath);

                    // Reverting the parent (e.g. m_LocalPosition) reverts all of its children
                    // (x, y, z) — same behaviour as the built‑in right‑click → Revert.
                    if (property is { prefabOverride: true })
                        PrefabUtility.RevertPropertyOverride(property, InteractionMode.UserAction);
                }
            }
            finally
            {
                serializedObject.Update();
            }
        }

        private static bool HasAnyOverrideOf(Object obj, string[] properties)
        {
            if (!TryGetSerializedObject(obj, out var serializedObject))
                return false;

            foreach (string propertyPath in properties)
            {
                var property = serializedObject.FindProperty(propertyPath);

                if (property is { prefabOverride: true })
                    return true;
            }

            return false;
        }

        private static bool TryGetSerializedObject(Object obj, out SerializedObject serializedObject)
        {
            var component = obj as Component;

            if (!component || !PrefabUtility.IsPartOfPrefabInstance(component))
            {
                serializedObject = null;
                return false;
            }

            serializedObject = new SerializedObject(component);
            return true;
        }
    }
}