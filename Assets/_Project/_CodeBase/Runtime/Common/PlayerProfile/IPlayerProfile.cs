using R3;

namespace CodeBase.Runtime.Common.PlayerProfile
{
    public interface IPlayerProfile
    {
        ReadOnlyReactiveProperty<int> Turn { get; }
        ReadOnlyReactiveProperty<float> MovementPoints { get; }

        void Reset();

        bool TryNextTurn();
        void AddMovementPoints(float points);
        bool TrySpendMovementPoints(float points);
    }
}