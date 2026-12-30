using ChocDino.UIFX;
using Modules.UI.UIViewSystem.Base;
using UnityEngine;
using UnityEngine.UI;

namespace CodeBase.Runtime.Core.Characteristics.UI
{
    public sealed class CharacterItemsUIView : BaseUIView
    {
        [SerializeField] private Image _image;
        [SerializeField] private Button _spellBookButton;
        [SerializeField] private GlowFilter _buttonEffect;
        //[SerializeField] private CharacterItems _items;
    }
}