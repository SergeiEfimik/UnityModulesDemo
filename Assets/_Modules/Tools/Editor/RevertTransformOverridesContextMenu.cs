using UnityEditor;
using UnityEngine;

namespace Modules.Tools.Editor
{
    public static class RevertTransformOverridesContextMenu
    {
        private const string ContextPrefix = "CONTEXT/";
        private const string ContextName = "/Revert Overrides";
        private const int MenuPriority = 110000;

        [MenuItem(ContextPrefix + nameof(Transform) + ContextName, false, MenuPriority)]
        private static void RevertOverridesTransform(MenuCommand command) =>
            TransformOverrides.Revert(command.context as Transform);

        [MenuItem(ContextPrefix + nameof(Transform) + ContextName, true, MenuPriority)]
        private static bool ValidateRevertOverridesTransform(MenuCommand command) =>
            TransformOverrides.HasAny(command.context as Transform);

        [MenuItem(ContextPrefix + nameof(RectTransform) + ContextName, false, MenuPriority)]
        private static void RevertOverridesRectTransform(MenuCommand command) =>
            TransformOverrides.Revert(command.context as RectTransform);

        [MenuItem(ContextPrefix + nameof(RectTransform) + ContextName, true, MenuPriority)]
        private static bool ValidateRevertOverridesRectTransform(MenuCommand command) =>
            TransformOverrides.HasAny(command.context as RectTransform);
    }
}