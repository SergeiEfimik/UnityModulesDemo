using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace Modules.Util.Timers
{
    public sealed class Timer : ITimer
    {
        private TimerType _type;
        private TimeSpan _delaySpan;
        private int _delayFrames;

        private CancellationTokenSource _cts = new();
        private bool _isCounting;
        private bool _isOneTime;
        private DateTime _timeStarted;
        private float _elapsed;

        public event Action Tick;

        public float Elapsed
        {
            get
            {
                if (_isCounting)
                    CalculateElapsed();

                return _elapsed;
            }
        }

        public void Init(TimerType type, int value = 1, bool isOneTime = false)
        {
            _type = type;

            switch (type)
            {
                case TimerType.Frame:
                    _delayFrames = value;
                    break;
                case TimerType.Minute: _delaySpan = TimeSpan.FromMinutes(value); break;
                default: _delaySpan = TimeSpan.FromSeconds(value); break;
            }

            _isOneTime = isOneTime;
        }

        public void Init(TimeSpan delay, bool isOneTime = false)
        {
            _type = TimerType.Span;
            _delaySpan = delay;
            _isOneTime = isOneTime;
        }

        public void Start()
        {
            if (_isCounting)
                return;

            _isCounting = true;

            if (_cts.IsCancellationRequested)
            {
                _cts.Dispose();
                _cts = new CancellationTokenSource();
            }

            _timeStarted = DateTime.UtcNow;

            _ = _isOneTime
                ? StartOneTimeTimer()
                : StartInfiniteTimer();
        }

        public void Stop()
        {
            if (!_isCounting)
                return;

            _isCounting = false;
            CalculateElapsed();
            _cts.Cancel();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private async UniTaskVoid StartInfiniteTimer()
        {
            while (!_cts.IsCancellationRequested)
            {
                if (!await StartTimer())
                    Tick?.Invoke();
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private async UniTaskVoid StartOneTimeTimer()
        {
            if (_cts.IsCancellationRequested)
                return;

            bool isCancelled = await StartTimer();

            _isCounting = false;
            _cts.Cancel();

            if (!isCancelled)
                Tick?.Invoke();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private async UniTask<bool> StartTimer()
        {
            bool isCancelled;

            if (_type == TimerType.Frame)
            {
                if (_delayFrames == 1)
                    isCancelled = await UniTask.NextFrame(_cts.Token)
                        .SuppressCancellationThrow();
                else
                    isCancelled = await UniTask
                        .DelayFrame(_delayFrames, PlayerLoopTiming.Update, _cts.Token)
                        .SuppressCancellationThrow();

                if (!isCancelled)
                    CalculateElapsed();
            }
            else
            {
                isCancelled = await UniTask
                    .Delay(_delaySpan, DelayType.UnscaledDeltaTime, PlayerLoopTiming.Update, _cts.Token)
                    .SuppressCancellationThrow();

                if (!isCancelled)
                    _elapsed = (float)_delaySpan.TotalSeconds;
            }

            return isCancelled;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void CalculateElapsed()
        {
            _elapsed = (float)(DateTime.UtcNow - _timeStarted).TotalSeconds;
        }
    }
}