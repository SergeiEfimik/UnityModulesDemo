using Modules.AssetManagement.Catalogs;
using UnityEngine;

namespace CodeBase.Runtime.Core.GameMap
{
    [CreateAssetMenu(menuName = MenuCategory + nameof(Modules.AssetManagement) + "/" + nameof(GameMapAssetCatalog),
        fileName = nameof(GameMapAssetCatalog))]
    public sealed class GameMapAssetCatalog : AssetCatalog, IGameMapAssetCatalog { }
}