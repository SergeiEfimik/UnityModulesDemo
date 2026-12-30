using CodeBase.Editor.Tools;
using Modules.Tools.Editor;
using UnityEditor;

namespace CodeBase.Editor
{
    public static partial class ProjectTools
    {
        private const string AlignSceneCameraName = MenuBarName + "Set Scene Camera Rotation " + Shortcut.Shift_1;

        [MenuItem(AlignSceneCameraName, false, AlignSceneCameraPriority)]
        private static void AlignSceneCamera()
        {
            SceneCameraSetup.SetRotation();
        }

        [MenuItem(AlignSceneCameraName, true)]
        private static bool ValidateAlignSceneCamera()
        {
            return SceneCameraSetup.Validate();
        }
    }
}