using Cysharp.Threading.Tasks;
using Modules.AssetManagement.Catalogs;
using UnityEngine;

namespace Modules.AssetManagement.Configs
{
    public interface IConfigProvider
    {
        T Get<T>(IAssetCatalog catalog) where T : ScriptableObject, IAsset;
        UniTask<T> GetAsync<T>(IAssetCatalog catalog) where T : ScriptableObject, IAsset;
        void Release<T>() where T : ScriptableObject, IAsset;
    }
}