using System.Collections.Generic;
using Modules.Input;
using UnityEngine;
using UnityEngine.EventSystems;
using VContainer;

namespace Modules.CameraControl
{
    public sealed partial class CameraService : ICameraService
    {
        private readonly IInputService _inputService;
        private readonly List<RaycastResult> _raycastResults = new();
        private EventSystem _eventSystem;

        [Inject]
        public CameraService(IInputService inputService)
        {
            _inputService = inputService;
        }

        public Camera Camera { get; private set; }

        public float OrthographicSize
        {
            set => Camera.orthographicSize = value;
        }

        public void Init(Camera camera, EventSystem eventSystem)
        {
            Camera = camera;
            _eventSystem = eventSystem;
        }

        public bool IsPointerOverUI()
        {
            var eventData = new PointerEventData(_eventSystem) { position = _inputService.UIPoint };
            _eventSystem.RaycastAll(eventData, _raycastResults);
            return _raycastResults.Count > 0;
        }

        public bool IsUIOverlapping(UIBehaviour target)
        {
            return IsPointerOverUI() && _raycastResults[0].gameObject != target.gameObject;
        }

        public bool TryGetRaycastCollider(LayerMask layerMask, out Collider2D collider)
        {
            var currentPoint = _inputService.UIPoint;
            var eventData = new PointerEventData(_eventSystem) { position = currentPoint };
            _eventSystem.RaycastAll(eventData, _raycastResults);

            if (_raycastResults.Count > 0)
            {
                collider = null;
                return false;
            }

            var ray = Camera.ScreenPointToRay(currentPoint);
            var hit = Physics2D.GetRayIntersection(ray, Mathf.Infinity, layerMask);
            collider = hit.collider;
            return collider;
        }

        public Vector3 ScreenToWorld(float worldZ = 0f)
        {
            var screenPoint = _inputService.UIPoint;
            float distanceFromCamera = worldZ - Camera.transform.position.z;
            return Camera.ScreenToWorldPoint(new Vector3(screenPoint.x, screenPoint.y, distanceFromCamera));
        }

        public Vector2 WorldToOverlay(Vector3 worldPosition, RectTransform overlayCanvasRect = null)
        {
            var screenPoint = RectTransformUtility.WorldToScreenPoint(Camera, worldPosition);

            if (overlayCanvasRect)
                return RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    overlayCanvasRect,
                    screenPoint,
                    Camera,
                    out var localPoint)
                    ? localPoint
                    : Vector2.zero;

            return screenPoint;
        }
    }
}