using System;

namespace Modules.ApplicationSpecific
{
    public interface IApplicationActivity
    {
        event Action OnFocusIn;
        event Action OnFocusOut;
        event Action OnQuit;

        bool IsFocused { get; }
        void Quit();
    }
}