using System;
using Cysharp.Threading.Tasks;

namespace Modules.Util.UnityUtil
{
    public interface IUnityMainThreadDispatcher
    {
        void Enqueue(Action action);
        UniTask EnqueueAsync(Action action);
        UniTask<T> EnqueueAsync<T>(Func<T> func);
    }
}