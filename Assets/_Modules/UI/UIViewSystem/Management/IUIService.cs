using System;
using Cysharp.Threading.Tasks;
using Modules.UI.UIViewSystem.Base;
using Modules.UI.UIViewSystem.Data;

namespace Modules.UI.UIViewSystem.Management
{
    public interface IUIService
    {
        UniTask<T> OpenAsync<T>(BaseUIViewContext context = null, OpenMode openMode = OpenMode.Overlay)
            where T : BaseUIView;

        UniTask Close<T>(Action callback = null) where T : BaseUIView;

        bool IsOpened<T>() where T : BaseUIView;
    }
}