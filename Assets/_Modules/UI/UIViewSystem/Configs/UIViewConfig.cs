using System;
using Modules.Scopes.Data;
using Modules.Util.Serialization;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.AddressableAssets;
#if UNITY_EDITOR
using Modules.UI.UIViewSystem.Base;
using Modules.Util.SystemUtil.Extensions;
using UnityEditor;
#endif

namespace Modules.UI.UIViewSystem.Configs
{
    [Serializable]
    public sealed class UIViewConfig
    {
        private const float LabelWidth = 140f;

        [HideLabel, ReadOnly, HorizontalGroup("Header", 20)]
        public int Index;

        [HideInInspector]
        public SerializedType Type;

        [HideLabel, HorizontalGroup("Header")]
        public AssetReference Asset;

        [HorizontalGroup("Scope", 160, LabelWidth = 40)]
        public Scope Scope = Scope.Scene;

        [LabelWidth(LabelWidth)]
        public bool ReleaseOnClose;

        [LabelWidth(LabelWidth)]
        public bool IgnoreSafeArea;

        [HorizontalGroup("Overlay", 180, LabelWidth = LabelWidth)]
        public bool UseOverlay = true;

        [HorizontalGroup("Overlay"), ShowIf("UseOverlay")]
        public bool CloseByOverlayTap;

        [HorizontalGroup("Sorting order", 180, LabelWidth = LabelWidth)]
        public bool OverrideSortingOrder;

        [HorizontalGroup("Sorting order", 155, LabelWidth = 95), ShowIf(nameof(OverrideSortingOrder))]
        public int SortingOrder;

        public bool IsCacheable => !ReleaseOnClose;

#if UNITY_EDITOR
        public bool TryUpdateType()
        {
            if (Asset == null)
                return false;

            string guid = Asset.AssetGUID;

            if (guid.IsNullOrEmpty())
                return false;

            string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            var asset = AssetDatabase.LoadMainAssetAtPath(assetPath);

            if (asset is not GameObject gameObject)
            {
                Debug.LogError($"Unsupported Asset Type: [{asset.GetType()}]\nAsset: [{assetPath}]");
                return false;
            }

            if (!gameObject.TryGetComponent<BaseUIView>(out var component))
            {
                Debug.LogError(
                    $"Can't find [{nameof(BaseUIView)}] component on gameObject [{asset.name}]\nAsset: [{assetPath}]",
                    gameObject);
                return false;
            }

            var type = component.GetType();

            if (Type == type)
                return false;

            Type = type;
            return true;
        }
#endif
    }
}