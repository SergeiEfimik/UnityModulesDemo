using UnityEditor;
using UnityEngine;

namespace Modules.Tools.Editor
{
    public static partial class CommonProjectTools
    {
        [MenuItem(MenuBarName + "Force Reserialize All Assets", false, ForceReserializeAllAssetsPriority)]
        private static void ForceReserializeAllAssets()
        {
            AssetDatabase.ForceReserializeAssets();
            AssetDatabase.SaveAssets();
            Debug.Log("All project assets and .meta files have been upgraded and re-saved!");
        }
    }
}