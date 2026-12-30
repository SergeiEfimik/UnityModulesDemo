using UnityEngine.AddressableAssets;

namespace Modules.AssetManagement.Catalogs
{
    public interface IAssetCatalog : IAsset
    {
        AssetReference Get<T>() where T : IAsset;
    }
}