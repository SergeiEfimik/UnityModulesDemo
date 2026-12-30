using UnityEngine;
using UnityEngine.EventSystems;

namespace Modules.CameraControl
{
    public partial interface ICameraService
    {
        Camera Camera { get; }
        float OrthographicSize { set; }

        void Init(Camera camera, EventSystem eventSystem);
        bool IsPointerOverUI();
        bool IsUIOverlapping(UIBehaviour target);
        bool TryGetRaycastCollider(LayerMask layerMask, out Collider2D collider);
        Vector3 ScreenToWorld(float worldZ = 0f);
        Vector2 WorldToOverlay(Vector3 worldPosition, RectTransform overlayCanvasRect = null);
    }
}