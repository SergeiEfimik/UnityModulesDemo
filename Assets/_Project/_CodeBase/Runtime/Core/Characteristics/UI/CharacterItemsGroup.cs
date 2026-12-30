using TMPro;
using UnityEngine;

namespace CodeBase.Runtime.Core.Characteristics.UI
{
    public sealed class CharacterItemsGroup : MonoBehaviour
    {
        [SerializeField] private TMP_Text _label;
        [SerializeField] private Transform _content;
    }
}