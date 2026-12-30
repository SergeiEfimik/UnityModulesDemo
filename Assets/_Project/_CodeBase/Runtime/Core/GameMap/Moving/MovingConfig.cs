using System.Collections.Generic;
using Modules.AssetManagement.Configs;
using UnityEngine;

namespace CodeBase.Runtime.Core.GameMap.Moving
{
    [CreateAssetMenu(menuName = MenuCategory + nameof(GameMap) + "/" + nameof(MovingConfig),
        fileName = nameof(MovingConfig))]
    public class MovingConfig : ConfigAsset
    {
        [Min(0.01f)]
        [SerializeField] private float _movingDuration = 0.25f;

        [SerializeField] private Dictionary<PassabilityType, float> _movingCost;
        [SerializeField] private Dictionary<WayPointVisualState, Color> _pointColors;

        public float MovingDuration => _movingDuration;

        public float GetMovingCost(PassabilityType type) => _movingCost[type];
        public Color GetPointColor(WayPointVisualState state) => _pointColors[state];
    }
}