using Modules.Scopes.Data;
using VContainer;

namespace Modules.Scopes
{
    public interface IResolverGetter
    {
        IObjectResolver Get(Scope scope);
    }
}