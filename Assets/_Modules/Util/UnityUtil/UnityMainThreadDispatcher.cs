using System;
using System.Collections.Concurrent;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Modules.Util.UnityUtil
{
    public sealed class UnityMainThreadDispatcher : IUnityMainThreadDispatcher, ITickable
    {
        private readonly ConcurrentQueue<Action> _executionQueue = new();
        private readonly int _mainThreadId;

        [Inject]
        public UnityMainThreadDispatcher()
        {
            _mainThreadId = Thread.CurrentThread.ManagedThreadId;
        }

        public void Enqueue(Action action)
        {
            if (Thread.CurrentThread.ManagedThreadId == _mainThreadId)
                action?.Invoke();
            else
                _executionQueue.Enqueue(action);
        }

        public async UniTask EnqueueAsync(Action action)
        {
            if (Thread.CurrentThread.ManagedThreadId == _mainThreadId)
            {
                action?.Invoke();
                return;
            }

            var tcs = new UniTaskCompletionSource();
            _executionQueue.Enqueue(() =>
            {
                try
                {
                    action?.Invoke();
                    tcs.TrySetResult();
                }
                catch (Exception exception)
                {
                    tcs.TrySetException(exception);
                }
            });

            await tcs.Task;
        }

        public async UniTask<T> EnqueueAsync<T>(Func<T> func)
        {
            if (Thread.CurrentThread.ManagedThreadId == _mainThreadId)
                return func();

            var tcs = new UniTaskCompletionSource<T>();
            _executionQueue.Enqueue(() =>
            {
                try
                {
                    var result = func();
                    tcs.TrySetResult(result);
                }
                catch (Exception ex)
                {
                    tcs.TrySetException(ex);
                }
            });

            return await tcs.Task;
        }

        public void Tick()
        {
            while (_executionQueue.TryDequeue(out var action))
            {
                try
                {
                    action?.Invoke();
                }
                catch (Exception ex)
                {
                    Debug.LogException(ex);
                }
            }
        }
    }
}