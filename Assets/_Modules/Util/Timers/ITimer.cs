using System;

namespace Modules.Util.Timers
{
    public interface ITimer
    {
        event Action Tick;
        float Elapsed { get; }
        void Init(TimerType type, int value = 1, bool isOneTime = false);
        void Init(TimeSpan delay, bool isOneTime = false);
        void Start();
        void Stop();
    }
}