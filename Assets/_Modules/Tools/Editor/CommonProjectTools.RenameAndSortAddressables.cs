using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEngine;

namespace Modules.Tools.Editor
{
    public static partial class CommonProjectTools
    {
        private const string RenameAndSortAddressablesName = MenuBarName + "Rename And Sort Addressables";

        [MenuItem(RenameAndSortAddressablesName, false, RenameAndSortAddressablesPriority)]
        private static void RenameAndSortAddressables()
        {
            var settings = AddressableAssetSettingsDefaultObject.Settings;

            if (!settings)
                return;

            RenameEachEntry(settings);
            SortGroups(settings);
        }

        private static void RenameEachEntry(AddressableAssetSettings settings)
        {
            foreach (var group in settings.groups)
            {
                if (!group)
                    continue;

                foreach (var entry in group.entries)
                {
                    string assetPath = AssetDatabase.GUIDToAssetPath(entry.guid);

                    if (string.IsNullOrEmpty(assetPath))
                        continue;

                    string assetName = Path.GetFileNameWithoutExtension(assetPath);

                    if (entry.address == assetName)
                        continue;

                    entry.address = assetName;
                    group.SetDirty(AddressableAssetSettings.ModificationEvent.EntryModified, entry, false, true);
                }
            }

            // Save all changes to trigger serialization
            settings.SetDirty(AddressableAssetSettings.ModificationEvent.BatchModification, null, true, true);
            AssetDatabase.SaveAssets();
        }

        private static void SortGroups(AddressableAssetSettings settings)
        {
            var sortSettings = AddressableAssetGroupSortSettings.GetSettings(settings);

            if (!sortSettings)
                return;

            var sortedGroups = settings.groups.OrderBy(g => g.Name).ToList();

            string[] newSortOrder = new string[sortedGroups.Count];

            for (int i = 0; i < sortedGroups.Count; i++)
                newSortOrder[i] = sortedGroups[i].Guid;

            sortSettings.sortOrder = newSortOrder;
            EditorUtility.SetDirty(sortSettings);
            AssetDatabase.SaveAssets();

            // Use reflection to update the tree view's cached sortOrderList so the Groups window reflects the new order immediately.
            // AddressableAssetsWindow and related types are internal, so we access them via reflection.
            var windowType =
                Type.GetType("UnityEditor.AddressableAssets.GUI.AddressableAssetsWindow, Unity.Addressables.Editor");

            if (windowType == null)
                return;

            var windows = Resources.FindObjectsOfTypeAll(windowType);

            foreach (var window in windows)
            {
                if (!window)
                    continue;

                // Navigate: window.m_GroupEditor.m_EntryTree
                var groupEditorField = windowType.GetField("m_GroupEditor",
                    BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

                if (groupEditorField == null)
                    continue;

                object groupEditor = groupEditorField.GetValue(window);

                if (groupEditor == null)
                    continue;

                var entryTreeField = groupEditor.GetType().GetField("m_EntryTree",
                    BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

                if (entryTreeField == null)
                    continue;

                object entryTree = entryTreeField.GetValue(groupEditor);

                if (entryTree == null)
                    continue;

                // Update state.sortOrderList
                var stateProp = entryTree.GetType().GetProperty("state",
                    BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

                if (stateProp != null)
                {
                    object treeState = stateProp.GetValue(entryTree);
                    var sortOrderListField = treeState.GetType().GetField("sortOrderList",
                        BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

                    if (sortOrderListField != null)
                        sortOrderListField.SetValue(treeState, new List<string>(newSortOrder));
                }

                // Call Reload() and Repaint()
                var reloadMethod = entryTree.GetType().GetMethod("Reload",
                    BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
                reloadMethod?.Invoke(entryTree, null);

                var repaintMethod = windowType.GetMethod("Repaint",
                    BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
                repaintMethod?.Invoke(window, null);
            }
        }
    }
}