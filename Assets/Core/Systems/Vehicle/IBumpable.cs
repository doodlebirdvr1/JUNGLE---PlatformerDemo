
using UnityEngine;
using Interactions;
using PlayerServices.Players;

namespace Vehicle
{
    public interface IBumpable : IDetectable
    {
        public void Bump(Vector3 target, float maxArcHeight, float damage, PlayerControllable playerControllable);

        public Rigidbody GetRigidbody();
    }
}