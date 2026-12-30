using UnityEngine;

namespace Modules.AssetManagement.Catalogs
{
    [CreateAssetMenu(menuName = MenuCategory + nameof(AssetManagement) + "/" + nameof(AdditionalSceneCatalog),
        fileName = nameof(AdditionalSceneCatalog))]
    public sealed class AdditionalSceneCatalog : AssetCatalog, IAdditionalSceneCatalog { }
}