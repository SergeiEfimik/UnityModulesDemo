using Modules.UI.UIViewSystem.Base;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace CodeBase.Runtime.Core.GameMap.UI
{
    public sealed class GameUIView : BaseUIView
    {
        [SerializeField] private AssetReference _mainBackground;
    }
}