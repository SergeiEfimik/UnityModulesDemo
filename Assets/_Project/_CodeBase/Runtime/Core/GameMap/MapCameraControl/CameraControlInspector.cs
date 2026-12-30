#if UNITY_EDITOR
using Cysharp.Threading.Tasks;
using Sirenix.OdinInspector;
using UnityEditorInternal;
using UnityEngine;

namespace CodeBase.Runtime.Core.GameMap.MapCameraControl
{
    public sealed class CameraControlInspector : MonoBehaviour
    {
        private ICameraController _controller;

        public void Inject(ICameraController cameraController)
        {
            _controller = cameraController;
        }

        private void Start()
        {
            while (ComponentUtility.MoveComponentUp(this)) { }
        }

        [Title("Debug")]
        [Button, HorizontalGroup("Buttons"), VerticalGroup("Buttons/Left")]
        private void Follow(Transform target) => _controller.Follow(target).Forget();

        [Button, HorizontalGroup("Buttons"), VerticalGroup("Buttons/Left")]
        private void PointAt(Transform target) => _controller.PointAt(target).Forget();

        [Button, HorizontalGroup("Buttons"), VerticalGroup("Buttons/Left")]
        private void PointAt(Vector3 position) => _controller.PointAt(position).Forget();

        [Title("")]
        [Button, HorizontalGroup("Buttons")]
        private void StopAutoMoving() => _controller.StopAutoMoving();
    }
}
#endif