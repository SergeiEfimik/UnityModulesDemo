using UnityEditor;

namespace Modules.Tools.Editor
{
    public static partial class CommonProjectTools
    {
        private const string DisableStartFromBootstrapSceneName =
            MenuBarName + "Disable Auto Start From Bootstrap Scene";

        [MenuItem(DisableStartFromBootstrapSceneName, false, DisableStartFromBootstrapScenePriority)]
        private static void DisableStartFromBootstrapScene()
        {
            bool value = EditorPrefs.GetBool(PrefsConstant.DisableStartFromBootstrap);
            value = !value;
            EditorPrefs.SetBool(PrefsConstant.DisableStartFromBootstrap, value);
            Menu.SetChecked(DisableStartFromBootstrapSceneName, value);
        }

        [MenuItem(DisableStartFromBootstrapSceneName, true)]
        private static bool ValidateDisableStartFromBootstrapScene()
        {
            bool value = EditorPrefs.GetBool(PrefsConstant.DisableStartFromBootstrap);
            Menu.SetChecked(DisableStartFromBootstrapSceneName, value);
            return true;
        }
    }
}