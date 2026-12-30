using CodeBase.Editor.Tools;
using UnityEditor;

namespace CodeBase.Editor
{
    public static partial class ProjectTools
    {
        [MenuItem(MenuBarName + "Replace prefabs in spawners on Scene", false, ReplacePrefabInSpawnersPriority)]
        private static void ReplacePrefabInSpawners()
        {
            PrefabReplacerWindow.ShowWindow();
        }
    }
}