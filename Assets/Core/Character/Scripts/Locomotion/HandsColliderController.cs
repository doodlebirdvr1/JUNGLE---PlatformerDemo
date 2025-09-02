using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Core.Locomotion
{
    public class HandsColliderController : MonoBehaviour
    {
        [SerializeField]
        private Player _player;

        [SerializeField]
        private List<Collider> _colliders = new List<Collider>();

        private void OnEnable()
        {
            EnableHandColliders(false);
            _player.OnMovementValueChange += EnableHandColliders;
        }
        private void OnDisable()
        {
            _player.OnMovementValueChange -= EnableHandColliders;

        }

        private void EnableHandColliders(bool enable)
        {
            foreach (var collider in _colliders)
            {
                collider.enabled = enable;
            }
        }


    }
}