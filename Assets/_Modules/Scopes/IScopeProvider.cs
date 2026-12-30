using System;
using Modules.Scopes.Data;
using VContainer;

namespace Modules.Scopes
{
    public interface IScopeProvider : IResolverGetter
    {
        IObjectResolver CreateChildAsSceneScope(Action<IContainerBuilder> builder);
        IObjectResolver CreateChildAs(Scope scope, Scope parent, Action<IContainerBuilder> builder);
        void ReleaseSceneScope();
    }
}