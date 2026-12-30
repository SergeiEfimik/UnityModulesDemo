using CodeBase.Editor.Tools;
using UnityEditor;

namespace CodeBase.Editor
{
    public static partial class ProjectTools
    {
        [MenuItem(MenuBarName + "Check Y Position", false, CheckYPositionPriority)]
        private static void CheckYPosition()
        {
            YPositionChecker.Check();
        }
    }
}