using UnityEngine;

namespace Modules.AssetManagement.Catalogs
{
    [CreateAssetMenu(menuName = MenuCategory + nameof(AssetManagement) + "/" + nameof(BaseSceneCatalog),
        fileName = nameof(BaseSceneCatalog))]
    public sealed class BaseSceneCatalog : AssetCatalog, IBaseSceneCatalog { }
}