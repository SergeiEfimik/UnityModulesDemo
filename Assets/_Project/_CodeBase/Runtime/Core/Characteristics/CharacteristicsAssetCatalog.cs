using Modules.AssetManagement.Catalogs;
using UnityEngine;

namespace CodeBase.Runtime.Core.Characteristics
{
    [CreateAssetMenu(
        menuName = MenuCategory + nameof(Modules.AssetManagement) + "/" + nameof(CharacteristicsAssetCatalog),
        fileName = nameof(CharacteristicsAssetCatalog))]
    public sealed class CharacteristicsAssetCatalog : AssetCatalog, ICharacteristicsAssetCatalog { }
}