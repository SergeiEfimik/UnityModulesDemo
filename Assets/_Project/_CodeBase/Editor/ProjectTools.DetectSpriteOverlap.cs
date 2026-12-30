using CodeBase.Editor.Tools.SpriteOverlap;
using UnityEditor;

namespace CodeBase.Editor
{
    public static partial class ProjectTools
    {
        [MenuItem(MenuBarName + "Detect Sprite Overlap", false, DetectSpriteOverlapPriority)]
        private static void DetectSpriteOverlap()
        {
            SpriteOverlapDetectorWindow.ShowWindow();
        }
    }
}