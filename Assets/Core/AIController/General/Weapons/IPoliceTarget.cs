using AI.Weapons;
using Interactions;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace AI
{
    public interface IPoliceTarget : IDetectable
    {
        public Transform transform { get; }
        public void Slow(float multiplier, float slowDuration);
        public void DisableControls(float duration);

        ///This is a solution to keep the player auth of the porjecile (smooth experience), to be removed once the AI can transfer auth
        public void ShootYourself(Vector3 position, float speed, float range, float duration, int layerMask);
    }
}