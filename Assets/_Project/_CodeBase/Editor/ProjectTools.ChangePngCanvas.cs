using CodeBase.Editor.Tools;
using UnityEditor;

namespace CodeBase.Editor
{
    public static partial class ProjectTools
    {
        [MenuItem(MenuBarName + "Change Png Canvas", false, ChangePngCanvasPriority)]
        private static void ChangePngCanvas()
        {
            PngCanvasChanger.Open();
        }
    }
}