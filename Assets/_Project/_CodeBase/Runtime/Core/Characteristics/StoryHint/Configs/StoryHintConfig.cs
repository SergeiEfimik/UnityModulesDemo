using Modules.AssetManagement.Configs;
using UnityEngine;

namespace CodeBase.Runtime.Core.Characteristics.StoryHint.Configs
{
    [CreateAssetMenu(menuName = MenuCategory + nameof(StoryHint) + "/" + nameof(StoryHintConfig),
        fileName = nameof(StoryHintConfig))]
    public sealed class StoryHintConfig : ConfigAsset { }
}