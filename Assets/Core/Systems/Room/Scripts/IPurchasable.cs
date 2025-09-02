using Fusion;
using PlayerServices.Players;
using System;

namespace Property
{
    public interface IPurchasable
    {
        public float Price { get; }
        public void Purchase(PlayerRef playerRef, PlayerControllable playerControllable);
        public bool IsPurchasable();

        public event Action<float> OnPriceChange;
    }
}