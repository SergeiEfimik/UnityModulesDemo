using System;
using R3;
using VContainer;

namespace CodeBase.Runtime.Common.PlayerProfile
{
    public sealed class PlayerProfile : IPlayerProfile, IDisposable
    {
        private const int InitialTurn = 1;
        private const float InitialMovementPoints = 999;

        private const int MaxTurn =
#if DEMO
            15;
#else
            100;
#endif

        private readonly ReactiveProperty<int> _turn = new(InitialTurn);
        private readonly ReactiveProperty<float> _movementPoints = new(InitialMovementPoints);

        [Inject]
        public PlayerProfile() { }

        public ReadOnlyReactiveProperty<int> Turn => _turn;
        public ReadOnlyReactiveProperty<float> MovementPoints => _movementPoints;

        public void Reset()
        {
            _turn.Value = InitialTurn;
            _movementPoints.Value = InitialMovementPoints;
        }

        public bool TryNextTurn()
        {
            if (_turn.CurrentValue < MaxTurn)
            {
                _turn.Value++;
                return true;
            }

            return false;
        }

        public void AddMovementPoints(float points)
        {
            if (points > 0)
                _movementPoints.Value += points;
        }

        public bool TrySpendMovementPoints(float points)
        {
            if (points < 0 || _movementPoints.Value < points)
                return false;

            _movementPoints.Value -= points;
            return true;
        }

        public void Dispose()
        {
            _turn.Dispose();
            _movementPoints.Dispose();
        }
    }
}