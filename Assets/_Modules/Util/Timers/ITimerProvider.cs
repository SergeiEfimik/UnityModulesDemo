using System;

namespace Modules.Util.Timers
{
    public interface ITimerProvider
    {
        event Action Second;
        ITimer GetTimer(TimerType type, int value = 1, bool isOneTime = false);
        ITimer GetTimer(TimeSpan delay, bool isOneTime = false);
        void ReturnTimer(ITimer timer);
    }
}