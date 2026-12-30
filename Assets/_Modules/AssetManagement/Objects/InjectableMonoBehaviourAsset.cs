using System.Runtime.CompilerServices;
using VContainer;
using VContainer.Unity;

namespace Modules.AssetManagement.Objects
{
    public abstract class InjectableMonoBehaviourAsset : MonoBehaviourAsset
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