using Cysharp.Threading.Tasks;

namespace Modules.AssetManagement.Catalogs
{
    public interface IAssetCatalogProvider
    {
        T Get<T>() where T : AssetCatalog;
        UniTask<T> GetAsync<T>() where T : AssetCatalog;
        void Release<T>() where T : AssetCatalog;
    }
}