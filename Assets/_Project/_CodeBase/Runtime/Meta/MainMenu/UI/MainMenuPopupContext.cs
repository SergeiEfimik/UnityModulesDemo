using Modules.UI.UIViewSystem.Base;

namespace CodeBase.Runtime.Meta.MainMenu.UI
{
    public sealed class MainMenuPopupContext : BaseUIViewContext
    {
        public readonly MainMenuPopupOpenView OpenView;

        public MainMenuPopupContext(MainMenuPopupOpenView openView)
        {
            OpenView = openView;
        }
    }
}