using System;
using System.Collections.Generic;
using Modules.Scopes.Data;
using Modules.Tools.Debug;
using VContainer;
using VContainer.Unity;
using Object = UnityEngine.Object;

namespace Modules.Scopes
{
    public sealed class ScopeProvider : IScopeProvider, IResolverGetter
    {
        private readonly Dictionary<Scope, LifetimeScope> _scopes;

        [Inject]
        public ScopeProvider(LifetimeScope parentScope)
        {
            _scopes = new Dictionary<Scope, LifetimeScope>
            {
                [Scope.Application] = parentScope
            };
        }

        IObjectResolver IResolverGetter.Get(Scope scope)
        {
            if (_scopes.TryGetValue(scope, out var lifetimeScope))
                return lifetimeScope.Container;

            this.LogWarning($"Scope [{scope}] not found. Using scope [{Scope.Application}] instead.");
            return _scopes[Scope.Application].Container;
        }

        public IObjectResolver CreateChildAsSceneScope(Action<IContainerBuilder> builder)
        {
            return CreateChildAs(Scope.Scene, Scope.Main, builder);
        }

        public IObjectResolver CreateChildAs(Scope scope, Scope parent, Action<IContainerBuilder> builder)
        {
            string scopeName =
#if UNITY_EDITOR
                $"{scope}Scope";
#else
                null;
#endif
            var childScope = _scopes[parent].CreateChild(builder, scopeName);
            _scopes[scope] = childScope;
            return childScope.Container;
        }

        public void ReleaseSceneScope()
        {
            if (!_scopes.TryGetValue(Scope.Scene, out var scope))
                return;

            if (scope)
            {
                Object.Destroy(scope.gameObject);
                scope.Dispose();
            }

            _scopes.Remove(Scope.Scene);
        }
    }
}