using CodeBase.Runtime.Common.UI;
using UnityEngine;
using UnityEngine.UI;

namespace CodeBase.Runtime.Core.Characteristics.UI
{
    public sealed class CharacteristicView : MonoBehaviour
    {
        [SerializeField] private LocalizedText _label;
        [SerializeField] private LocalizedText _number;
        [SerializeField] private Slider _progressBar;

        public string Label { get; set; }
        public string Number { get; set; }

        // public void Awake() { }

        // public void Start() { }

        // public void Update() { }

        // В PlayerProfile :
        // int Value >= 0;
        // int maxValue = 20;
        // _number (Value " / " maxValue) to String
    }
}