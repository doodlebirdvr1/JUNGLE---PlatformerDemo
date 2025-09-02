using PlayerServices.Players;

namespace AI
{
    public interface IIllegalTarget
    {
        public void UpdateWantedValue(PlayerControllable player);
    }
}