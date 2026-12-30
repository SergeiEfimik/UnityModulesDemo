using ChocDino.UIFX;
using TMPro;
using UnityEngine;

namespace CodeBase.Runtime.Core.GameMap.UI.InfoPanel
{
    public sealed class InfoView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _counter;
        [SerializeField] private DropShadowFilter _uifx;
    }
}