using Modules.UI.UIViewSystem.Base;

namespace Modules.UI.UIViewSystem.Management
{
    public interface IActiveUIView
    {
        bool IsActive(BaseUIView view);
        bool IsActive<T>() where T : BaseUIView;
    }
}