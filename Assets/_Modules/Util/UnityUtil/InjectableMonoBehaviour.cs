using System.Runtime.CompilerServices;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Modules.Util.UnityUtil
{
    public abstract class InjectableMonoBehaviour : MonoBehaviour
    {
        private IObjectResolver _resolver;

        [Inject]
        public virtual void Construct(LifetimeScope scope)
        {
            _resolver = scope.Container;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected T Resolve<T>(object key = null) => (T)_resolver.Resolve(typeof(T), key);
    }
}