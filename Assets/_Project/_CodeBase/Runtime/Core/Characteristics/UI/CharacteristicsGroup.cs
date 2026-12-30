using System.Collections.Generic;
using UnityEngine;

namespace CodeBase.Runtime.Core.Characteristics.UI
{
    public sealed class CharacteristicsGroup : MonoBehaviour
    {
        [SerializeField] private Dictionary<string, CharacteristicView> _characteristics;
    }
}