using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Rendering;
#if UNITY_EDITOR
using System.Linq;
using Modules.AssetManagement.Utils;
using Modules.Util.SystemUtil.Extensions;
using Modules.Util.UnityUtil.Extensions;
using UnityEditor;
using UnityEditor.AddressableAssets;
#endif

namespace Modules.AssetManagement.Catalogs
{
    public abstract class AssetCatalog : ScriptableObject, IAssetCatalog
    {
        protected const string MenuCategory = "_GameConfigs/";

        [ReadOnly]
        [DictionaryDrawerSettings(DisplayMode = DictionaryDisplayOptions.ExpandedFoldout, KeyLabel = "")]
        [SerializeField] private Dictionary<string, AssetReference> _assets;

        private Dictionary<Type, AssetReference> _assetsByType;

        public AssetReference Get<T>() where T : IAsset => AssetsByType[typeof(T)];
        public AssetReference Get(Type type) => AssetsByType[type];

        private Dictionary<Type, AssetReference> AssetsByType
        {
            get
            {
                if (_assetsByType != null)
                    return _assetsByType;

                if (_assets is { Count: > 0 })
                {
                    _assetsByType = new Dictionary<Type, AssetReference>(_assets.Count);

                    foreach (var asset in _assets)
                        _assetsByType.Add(Type.GetType(asset.Key)!, asset.Value);
                }
                else
                {
                    _assetsByType = new Dictionary<Type, AssetReference>();
                }

                return _assetsByType;
            }
        }

        private void OnDestroy() => Addressables.Release(this);

#if UNITY_EDITOR
        [HideLabel, PropertyOrder(2)]
        [ValidateInput("ValidateAssetsValues", "All elements must be IAsset or scene asset")]
        [ValidateInput("ValidateAssetsAreAddressables", "All elements must be Addressables.")]
        [ListDrawerSettings(ShowFoldout = false, ShowPaging = false)]
        [SerializeField] private List<AssetReference> _editorAssets;

        public void UpdateCatalog() => ValidateAssetsValues();

        protected bool TryAdd(Type type, string guid)
        {
            var assetReference = new AssetReference(guid);

            if (!TryAddOrModify(type, assetReference))
                return false;

            _editorAssets.Add(assetReference);
            return true;
        }

        [Button(ButtonSizes.Medium)]
        protected void SortAlphabetically()
        {
            if (_editorAssets == null || _editorAssets.Count == 0)
                return;

            _editorAssets.Sort((x, y) =>
                string.Compare(x.editorAsset.name, y.editorAsset.name, StringComparison.Ordinal));

            this.UpdateAsset();
        }

        private bool ValidateAssetsValues()
        {
            bool wasChanged = false;

            if (_assets == null)
            {
                _assets = new SerializedDictionary<string, AssetReference>();
                wasChanged = true;
            }

            if (_editorAssets == null)
            {
                _editorAssets = new List<AssetReference>();
                wasChanged = true;
            }

            if (wasChanged)
            {
                this.UpdateAsset();
                return true;
            }

            var editorAssets = _editorAssets.Distinct(new AssetReferenceComparer()).ToList();

            if (_editorAssets.Count != editorAssets.Count)
            {
                Debug.LogWarning($"Duplicates were removed, count [{_editorAssets.Count}] -> [{editorAssets.Count}]");
                _editorAssets = editorAssets;
                wasChanged = true;
            }

            if (_editorAssets.Count == 0)
            {
                if (_assets.Count > 0)
                {
                    _assets.Clear();
                    this.UpdateAsset();
                }

                return true;
            }

            if (_assets.Count > 0)
            {
                var refreshedAssets = _assets.Where(asset =>
                        Type.GetType(asset.Key).Implements<IAsset>() &&
                        asset.Value != null && !asset.Value.AssetGUID.IsNullOrEmpty() &&
                        _editorAssets.Any(editorAsset => editorAsset.AssetGUID == asset.Value.AssetGUID))
                    .ToDictionary(kv => Type.GetType(kv.Key), kv => kv.Value);

                if (_assets.Count != refreshedAssets.Count)
                {
                    _assets = new SerializedDictionary<string, AssetReference>();

                    if (refreshedAssets.Count > 0)
                        foreach (var asset in refreshedAssets)
                        {
                            _assets.Add(new string(asset.Key.AssemblyQualifiedName),
                                new AssetReference(asset.Value.AssetGUID));
                        }

                    wasChanged = true;
                }
            }

            bool isOK = true;
            var addressableSettings = AddressableAssetSettingsDefaultObject.Settings;

            foreach (var reference in _editorAssets)
            {
                if (reference == null)
                {
                    isOK = false;
                    continue;
                }

                string guid = reference.AssetGUID;

                if (guid.IsNullOrEmpty())
                {
                    isOK = false;
                    continue;
                }

                if (_assets.Values.Any(a => a.AssetGUID == guid))
                    continue;

                if (!IsAssetAddressable(guid))
                {
                    Debug.LogError($"Asset with guid [{guid}] isn't Addressable");
                    isOK = false;
                    continue;
                }

                string assetPath = AssetDatabase.GUIDToAssetPath(guid);
                var asset = AssetDatabase.LoadMainAssetAtPath(assetPath);

                if (asset is SceneAsset scene)
                {
                    if (scene.TryGetSceneType(out var type))
                    {
                        if (TryAddOrModify(type, reference))
                            wasChanged = true;
                    }
                    else
                    {
                        Debug.LogError($"Unsupported scene: [{scene.name}]\nAsset: [{assetPath}]", scene);
                    }
                }
                else if (asset is IAsset)
                {
                    if (TryAddOrModify(asset.GetType(), reference))
                        wasChanged = true;
                }
                else if (asset is GameObject gameObject)
                {
                    var component = gameObject.GetComponent<IAsset>();

                    if (component != null)
                    {
                        if (TryAddOrModify(component.GetType(), reference))
                            wasChanged = true;
                    }
                    else
                    {
                        Debug.LogError(
                            $"Can't find [{nameof(IAsset)}] component on gameObject [{asset.name}]\nAsset: [{assetPath}]",
                            gameObject);
                    }
                }
                else
                {
                    isOK = false;
                    Debug.LogError($"Unsupported Asset Type: [{asset.GetType()}]\nAsset: [{assetPath}]");
                }
            }

            if (wasChanged)
                this.UpdateAsset();

            return isOK;

            bool IsAssetAddressable(string guid)
            {
                var entry = addressableSettings.FindAssetEntry(guid);

                if (entry != null)
                    return true;

                Debug.LogError($"Can't find guid [{guid}] in Addressables. Start finding in each group.");
                return IsAssetInAnyAddressableGroup(guid);
            }

            bool IsAssetInAnyAddressableGroup(string guid)
            {
                foreach (var group in addressableSettings.groups)
                {
                    if (!group)
                    {
                        Debug.LogError("Addressable group is empty");
                        continue;
                    }

                    if (group.entries.Any(entry => entry != null && entry.guid == guid))
                        return true;
                }

                return false;
            }
        }

        private bool TryAddOrModify(Type type, AssetReference reference)
        {
            var newReference = new AssetReference(reference.AssetGUID);

            var asset = _assets.FirstOrDefault(a => a.Key == type.AssemblyQualifiedName);

            if (asset.Key == null)
            {
                _assets[type.AssemblyQualifiedName!] = newReference;
                Debug.LogWarning($"Add record for [{type}] with [{reference.AssetGUID}]");
                return true;
            }

            if (asset.Value?.AssetGUID == reference.AssetGUID)
                return false;

            _assets[asset.Key] = newReference;
            Debug.LogWarning($"Changed record for [{type}] with [{reference.AssetGUID}]");
            return true;
        }

        private bool ValidateAssetsAreAddressables() =>
            _editorAssets != null &&
            _editorAssets.All(a => a != null && !a.AssetGUID.IsNullOrEmpty());

        private struct AssetReferenceComparer : IEqualityComparer<AssetReference>
        {
            public bool Equals(AssetReference x, AssetReference y)
            {
                return x == y || (x != null && y != null && x.AssetGUID == y.AssetGUID);
            }

            public int GetHashCode(AssetReference obj)
            {
                string guid = obj.AssetGUID;
                return guid.IsNullOrEmpty()
                    ? 0
                    : guid.GetHashCode();
            }
        }
#endif
    }
}