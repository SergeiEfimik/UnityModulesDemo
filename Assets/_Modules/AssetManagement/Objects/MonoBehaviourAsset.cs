using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Modules.AssetManagement.Objects
{
    public abstract class MonoBehaviourAsset : MonoBehaviour, IAsset
    {
        protected virtual void OnDestroy() => Addressables.ReleaseInstance(gameObject);
    }
}