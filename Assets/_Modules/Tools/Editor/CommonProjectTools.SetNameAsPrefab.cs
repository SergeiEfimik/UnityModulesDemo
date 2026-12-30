using System.IO;
using UnityEditor;
using UnityEditorInternal;

namespace Modules.Tools.Editor
{
    public static partial class CommonProjectTools
    {
        private const string SetNameAsPrefabName =
            MenuBarName + "Set Name As Prefab " + Shortcut.Ctrl_Shift_Minus;

        [MenuItem(SetNameAsPrefabName, false, SetNameAsPrefabPriority)]
        private static void SetNameAsPrefab()
        {
            foreach (var gameObject in Selection.gameObjects)
            {
                if (!gameObject)
                    continue;

                if (PrefabUtility.GetPrefabInstanceStatus(gameObject) != PrefabInstanceStatus.Connected)
                    continue;

                var prefabParent = PrefabUtility.GetCorrespondingObjectFromSource(gameObject);

                if (!prefabParent)
                    continue;

                string assetPath = AssetDatabase.GetAssetPath(prefabParent);

                if (string.IsNullOrEmpty(assetPath))
                    continue;

                string prefabName = Path.GetFileNameWithoutExtension(assetPath);
                Undo.RecordObject(gameObject, "Set Name As Prefab");
                gameObject.name = prefabName;
            }

            Undo.FlushUndoRecordObjects();
            InternalEditorUtility.RepaintAllViews();
        }

        [MenuItem(SetNameAsPrefabName, true)]
        private static bool ValidateSetNameAsPrefab()
        {
            foreach (var gameObject in Selection.gameObjects)
            {
                if (!gameObject)
                    continue;

                if (PrefabUtility.GetPrefabInstanceStatus(gameObject) == PrefabInstanceStatus.Connected)
                    return true;
            }

            return false;
        }
    }
}