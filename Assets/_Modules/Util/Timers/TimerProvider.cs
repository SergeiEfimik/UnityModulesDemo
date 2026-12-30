using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Modules.Util.Pools;
using VContainer;
using VContainer.Unity;

namespace Modules.Util.Timers
{
    public sealed class TimerProvider : ITimerProvider
    {
        private readonly CancellationToken _ct;
        private readonly ObjectPool<Timer> _pool = new();

        [Inject]
        public TimerProvider(LifetimeScope applicationScope)
        {
            _ct = applicationScope.GetCancellationTokenOnDestroy();
            _ = StartTimer();
        }

        public event Action Second;

        public ITimer GetTimer(TimerType type, int value = 1, bool isOneTime = false)
        {
            var timer = _pool.GetObject();
            timer.Init(type, value, isOneTime);
            return timer;
        }

        public ITimer GetTimer(TimeSpan delay, bool isOneTime = false)
        {
            var timer = _pool.GetObject();
            timer.Init(delay, isOneTime);
            return timer;
        }

        public void ReturnTimer(ITimer timer)
        {
            _pool.ReturnObject((Timer)timer);
        }

        private async UniTaskVoid StartTimer()
        {
            var delay = TimeSpan.FromSeconds(1);

            while (!_ct.IsCancellationRequested)
            {
                await UniTask.Delay(delay, DelayType.UnscaledDeltaTime, PlayerLoopTiming.Update, _ct)
                    .SuppressCancellationThrow();
                Second?.Invoke();
            }

            _pool.ApplyToAll(StopTimer);
        }

        private static void StopTimer(Timer timer)
        {
            timer.Stop();
        }
    }
}