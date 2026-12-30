using CodeBase.Runtime.Common.UI;
using Modules.UI.UIViewSystem.Base;
using UnityEngine;
using UnityEngine.UI;

namespace CodeBase.Runtime.Core.SpellBook.UI
{
    public sealed class SpellBookUIView : BaseUIView
    {
        [SerializeField] private LocalizedText _pageTitleLeft;
        [SerializeField] private LocalizedText _pageTitleRight;
        [SerializeField] private LocalizedText _pageNumberLeft;
        [SerializeField] private LocalizedText _pageNumberRight;
        [SerializeField] private Button _pagePrevious;
        [SerializeField] private Button _pageNext;
        [SerializeField] private Button _tabBattle;
        [SerializeField] private Button _tabWorld;
    }
}