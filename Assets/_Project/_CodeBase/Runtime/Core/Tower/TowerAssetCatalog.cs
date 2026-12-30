using Modules.AssetManagement.Catalogs;
using UnityEngine;

namespace CodeBase.Runtime.Core.Tower
{
    [CreateAssetMenu(menuName = MenuCategory + nameof(Modules.AssetManagement) + "/" + nameof(TowerAssetCatalog),
        fileName = nameof(TowerAssetCatalog))]
    public sealed class TowerAssetCatalog : AssetCatalog, ITowerAssetCatalog { }
}