using System;
using System.Linq;
using UnityEditor;
using UnityEditorInternal;

namespace Modules.Tools.Editor
{
    public static partial class CommonProjectTools
    {
        private const string SortChildrenAlphabeticallyName =
            MenuBarName + "Sort Children Alphabetically " + Shortcut.Ctrl_Shift_Equals;

        [MenuItem(SortChildrenAlphabeticallyName, false, SortChildrenAlphabeticallyPriority)]
        private static void SortChildrenAlphabetically()
        {
            foreach (var gameObject in Selection.gameObjects)
            {
                if (!gameObject)
                    continue;

                var transform = gameObject.transform;
                int childCount = transform.childCount;

                if (childCount <= 1)
                    continue;

                // Collect children's names and sort
                string[] names = new string[childCount];

                for (int i = 0; i < childCount; i++)
                    names[i] = transform.GetChild(i).name;

                Array.Sort(names, StringComparer.InvariantCultureIgnoreCase);

                // Register complete undo for the parent transform to track sibling index changes
                Undo.RegisterCompleteObjectUndo(transform, "Sort Children Alphabetically");

                // Sort children by setting their names to match sorted order,
                // then using SetSiblingIndex to reorder
                for (int i = 0; i < childCount; i++)
                {
                    var child = transform.GetChild(i);

                    if (child.name == names[i])
                        continue;

                    // Find the child with the name that should be at position i
                    for (int j = i + 1; j < childCount; j++)
                    {
                        child = transform.GetChild(j);

                        if (child.name != names[i])
                            continue;

                        child.SetSiblingIndex(i);
                        break;
                    }
                }
            }

            InternalEditorUtility.RepaintAllViews();
        }

        [MenuItem(SortChildrenAlphabeticallyName, true)]
        private static bool ValidateSortChildrenAlphabetically()
        {
            return Selection.gameObjects.Length > 0 &&
                   Selection.gameObjects.Any(gameObject => gameObject?.transform.childCount > 0);
        }
    }
}