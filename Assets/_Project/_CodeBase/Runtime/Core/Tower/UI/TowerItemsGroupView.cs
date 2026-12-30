using Modules.AssetManagement.Objects;
using TMPro;
using UnityEngine;

namespace CodeBase.Runtime.Core.Tower.UI
{
    public sealed class TowerItemsGroupView : MonoBehaviourAsset
    {
        [SerializeField] private TMP_Text _label;
        [SerializeField] private Transform _content;
    }
}