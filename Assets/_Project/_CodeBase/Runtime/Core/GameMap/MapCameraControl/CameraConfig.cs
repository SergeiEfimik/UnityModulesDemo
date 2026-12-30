using Modules.AssetManagement.Configs;
using Sirenix.OdinInspector;
using UnityEngine;

namespace CodeBase.Runtime.Core.GameMap.MapCameraControl
{
    [CreateAssetMenu(menuName = MenuCategory + nameof(GameMap) + "/" + nameof(CameraConfig),
        fileName = nameof(CameraConfig))]
    public sealed class CameraConfig : ConfigAsset
    {
        [Title("Default values")]
        [SerializeField] private Vector3 _defaultPosition = new(78f, 50f, 68f);
        [SerializeField] private float _defaultRotationX = 55f;
        [SerializeField] private float _defaultOrthographicSize = 20f;
        [SerializeField] private Rect _gameMapRect = new(Vector2.zero, new Vector2(164f, 200f));

        [Title("Zoom")]
        [SerializeField] private Vector2 _orthographicSizeLimit = new(5f, 20f);
        [SerializeField] private float _zoomSpeed = 270f;
        [SerializeField] private float _zoomSmoothing = 7f;

        [Title("Moving")]
        [Min(0)]
        [SerializeField] private float _keyboardMoveSpeed = 1f;

        [Title("PointAt")]
        [Min(0)]
        [SerializeField] private float _pointAtSpeed = 1f;

        [Range(0.05f, 1f)]
        [SerializeField] private float _autoMoveDistanceFactor = 0.25f;

        [Min(0f)]
        [SerializeField] private float _minPointAtDuration = 0.2f;

        [Min(0f)]
        [SerializeField] private float _maxAutoMoveDuration = 2f;

        [Min(0f)]
        [SerializeField] private float _maxAutoZoomDuration = 1f;

        [SerializeField] private float _targetOffsetY;

        public Vector3 DefaultPosition => _defaultPosition;
        public float DefaultRotationX => _defaultRotationX;
        public float DefaultOrthographicSize => _defaultOrthographicSize;
        public Rect GameMapRect => _gameMapRect;

        public float MinOrthographicSize => _orthographicSizeLimit.x;
        public float ZoomSpeed => _zoomSpeed;
        public float ZoomSmoothing => _zoomSmoothing;
        public float TargetOffsetY => _targetOffsetY;

        private float MaxOrthographicSize => _orthographicSizeLimit.y;

        public float ClampOrthographicSize(float value) =>
            Mathf.Clamp(value, MinOrthographicSize, MaxOrthographicSize);

        public float GetPointAtDuration(Vector3 direction, float orthographicSize, float gameMapDiagonalSqr) =>
            Mathf.Max(
                GetMoveDuration(direction, gameMapDiagonalSqr),
                GetZoomDuration(orthographicSize),
                _minPointAtDuration) /
            _pointAtSpeed;

        public float GetNavigateSpeed(float orthographicSize) =>
            _keyboardMoveSpeed * orthographicSize;

        private float GetMoveDuration(Vector3 direction, float gameMapDiagonalSqr) =>
            Mathf.Min(direction.sqrMagnitude / gameMapDiagonalSqr * _autoMoveDistanceFactor * _maxAutoMoveDuration,
                _maxAutoMoveDuration);

        private float GetZoomDuration(float orthographicSize) =>
            GetOrthographicSizeRatio(orthographicSize) * _maxAutoZoomDuration;

        private float GetOrthographicSizeRatio(float value) =>
            (value - MinOrthographicSize) / (MaxOrthographicSize - MinOrthographicSize);
    }
}