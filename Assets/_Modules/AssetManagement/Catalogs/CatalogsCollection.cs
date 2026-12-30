using Modules.Util.SystemUtil.Extensions;
using UnityEngine;
#if UNITY_EDITOR
using Modules.Util.UnityUtil.Extensions;
using Sirenix.OdinInspector;
using UnityEditor;
using UnityEditor.AddressableAssets;
#endif

namespace Modules.AssetManagement.Catalogs
{
    [CreateAssetMenu(menuName = MenuCategory + nameof(AssetManagement) + "/" + nameof(CatalogsCollection),
        fileName = nameof(CatalogsCollection))]
    public sealed class CatalogsCollection : AssetCatalog, ICatalogsCollection
    {
#if UNITY_EDITOR
        [ValidateInput("ValidateCatalogsFolder")]
        [SerializeField] private Object _catalogsFolder;

        private static CatalogsCollection _instance;

        private static CatalogsCollection Instance
        {
            get
            {
                if (!_instance)
                    UnityObjectExtension.TryFindConfig(out _instance);

                return _instance;
            }
        }

        public static void UpdateCatalogs() => Instance.FillAndUpdate();

        [Button]
        private void FillAndUpdate()
        {
            if (!_catalogsFolder)
                return;

            string[] catalogGUIDs = AssetDatabase.FindAssets(
                $"t:{nameof(AssetCatalog)}",
                new[] { AssetDatabase.GetAssetPath(_catalogsFolder) });

            foreach (string catalogGUID in catalogGUIDs)
            {
                string sourceFile = AssetDatabase.GUIDToAssetPath(catalogGUID);

                if (sourceFile.IsNullOrEmpty())
                    continue;

                var catalog = AssetDatabase.LoadAssetAtPath<AssetCatalog>(sourceFile);

                if (!catalog)
                {
                    Debug.LogWarning($"File '{sourceFile}' isn't {nameof(AssetCatalog)}");
                    continue;
                }

                if (catalog == this)
                    continue;

                catalog.UpdateCatalog();
                var addressableSettings = AddressableAssetSettingsDefaultObject.Settings;
                var addressableEntry = addressableSettings.FindAssetEntry(catalogGUID);

                if (addressableEntry == null)
                {
                    Debug.LogWarning($"{nameof(AssetCatalog)} '{catalog.name}' isn't Addressable");
                    continue;
                }

                if (TryAdd(catalog.GetType(), catalogGUID))
                    Debug.Log($"{catalog.GetType().Name} '{catalog.name}' was added to {nameof(CatalogsCollection)}");
            }

            UpdateCatalog();
            SortAlphabetically();
        }

        private bool ValidateCatalogsFolder() => _catalogsFolder;
#endif
    }
}