using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Modules.UI.UIViewSystem.Base;
using R3;

namespace Modules.UI.UIViewSystem.Management
{
    public sealed class UIViewQueue
    {
        private readonly CompositeDisposable _disposable = new();
        private readonly Queue<Func<UniTask<BaseUIView>>> _queue = new();

        private bool _isProcessing;

        public void StartProcessing() { }

        public UniTask<T> Enqueue<T>(Func<UniTask<T>> openFunc) where T : BaseUIView
        {
            var tcs = new UniTaskCompletionSource<T>();

            _queue.Enqueue(async () =>
            {
                var result = await openFunc();
                tcs.TrySetResult(result);

                return result;
            });

            TryProcessNext();

            return tcs.Task;
        }

        private void TryProcessNext()
        {
            if (_isProcessing)
                return;

            if (_queue.Count == 0)
                return;

            _isProcessing = true;

            UniTask.Void(async () =>
            {
                var openFunc = _queue.Dequeue();
                var view = await openFunc();

                if (!view)
                {
                    _isProcessing = false;
                    TryProcessNext();

                    return;
                }

                view.OnClose.Subscribe(_ =>
                {
                    _isProcessing = false;
                    TryProcessNext();
                }).AddTo(_disposable);
            });
        }

        public void Dispose()
        {
            _disposable.Dispose();
            _queue.Clear();
        }
    }
}