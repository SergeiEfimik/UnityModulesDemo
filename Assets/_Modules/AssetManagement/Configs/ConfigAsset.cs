using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Modules.AssetManagement.Configs
{
    public abstract class ConfigAsset : ScriptableObject, IAsset
    {
        protected const string MenuCategory = "_GameConfigs/";

        private void OnDestroy() => Addressables.Release(this);
    }
}