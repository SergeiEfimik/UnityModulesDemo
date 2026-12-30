using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace CodeBase.Runtime.Core.GameMap.MapCameraControl
{
    public interface ICameraController
    {
        UniTask Follow(Transform target, CancellationToken cancellationToken = default);
        UniTask PointAt(Transform target, CancellationToken cancellationToken = default);
        UniTask PointAt(Vector3 position, CancellationToken cancellationToken = default);
        void StopAutoMoving();
        void Enable();
        void Disable();
    }
}