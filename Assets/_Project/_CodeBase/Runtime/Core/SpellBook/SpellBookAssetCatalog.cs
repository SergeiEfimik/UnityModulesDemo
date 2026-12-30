using Modules.AssetManagement.Catalogs;
using UnityEngine;

namespace CodeBase.Runtime.Core.SpellBook
{
    [CreateAssetMenu(menuName = MenuCategory + nameof(Modules.AssetManagement) + "/" + nameof(SpellBookAssetCatalog),
        fileName = nameof(SpellBookAssetCatalog))]
    public sealed class SpellBookAssetCatalog : AssetCatalog, ISpellBookAssetCatalog { }
}