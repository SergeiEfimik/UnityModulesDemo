using Modules.AssetManagement.Catalogs;
using UnityEngine;

namespace CodeBase.Runtime.Core.Dungeon
{
    [CreateAssetMenu(menuName = MenuCategory + nameof(Modules.AssetManagement) + "/" + nameof(DungeonAssetCatalog),
        fileName = nameof(DungeonAssetCatalog))]
    public sealed class DungeonAssetCatalog : AssetCatalog, IDungeonAssetCatalog { }
}