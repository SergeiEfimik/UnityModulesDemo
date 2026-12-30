using UnityEngine;

namespace Modules.AssetManagement.Catalogs
{
    [CreateAssetMenu(menuName = MenuCategory + nameof(AssetManagement) + "/" + nameof(BaseAssetCatalog),
        fileName = nameof(BaseAssetCatalog))]
    public sealed class BaseAssetCatalog : AssetCatalog, IBaseAssetCatalog { }
}