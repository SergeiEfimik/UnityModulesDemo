using UnityEditor;
using UnityEngine;

namespace Modules.Tools.Editor
{
    public static partial class CommonProjectTools
    {
        private const string RevertTransformOverridesName =
            MenuBarName + "Revert Overrides on Selected Transform " + Shortcut.Ctrl_Tilde;

        [MenuItem(RevertTransformOverridesName, false, RevertTransformOverridesPriority)]
        private static void RevertTransformOverrides()
        {
            var selected = Selection.activeGameObject;

            if (!selected)
                return;

            if (selected.TryGetComponent<RectTransform>(out var rectTransform))
                TransformOverrides.Revert(rectTransform);
            else if (selected.TryGetComponent<Transform>(out var transform))
                TransformOverrides.Revert(transform);
        }

        [MenuItem(RevertTransformOverridesName, true)]
        private static bool ValidateRevertTransformOverrides()
        {
            var selected = Selection.activeGameObject;

            if (!selected)
                return false;

            if (selected.TryGetComponent<RectTransform>(out var rectTransform))
                return TransformOverrides.HasAny(rectTransform);

            if (selected.TryGetComponent<Transform>(out var transform))
                return TransformOverrides.HasAny(transform);

            return false;
        }
    }
}