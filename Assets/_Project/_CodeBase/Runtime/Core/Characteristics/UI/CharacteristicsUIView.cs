using CodeBase.Runtime.Common.UI;
using Modules.UI.UIViewSystem.Base;
using UnityEngine;

namespace CodeBase.Runtime.Core.Characteristics.UI
{
    public sealed class CharacteristicsUIView : BaseUIView
    {
        [SerializeField] private PortraitView _portraitView;
        [SerializeField] private CharacteristicsGroup _characteristics;
    }
}