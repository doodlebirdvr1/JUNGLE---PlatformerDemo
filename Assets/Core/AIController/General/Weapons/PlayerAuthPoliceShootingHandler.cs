using AI.Weapons;
using Fusion;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AI
{
    /// <summary>
    /// This is meant to be temporary, a solution for player to be the auth of the projectile until it can take control of the cop
    /// Once cop can change state auth, remove this class and shoot from the <see cref="Taser"/>
    /// </summary>
    public class PlayerAuthPoliceShootingHandler : NetworkBehaviour
    {
        [SerializeField]
        private Transform _shotTarget;
        [SerializeField]//resolving bug where RPC wouldn't sent the prefab TODO: fix issue and use projectile from the weapon
        private Projectile _projectilePrefab;

        public void ShootYourself(Vector3 position, float speed, float range, float duration, int layerMask)
        {
            RPC_ShootYourself(position, speed, range, duration, layerMask);
        }

        #region RPC

        [Rpc(sources: RpcSources.All, targets: RpcTargets.StateAuthority)]
        public void RPC_ShootYourself(Vector3 position, float speed, float range, float duration, int layerMask)
        {
            Vector3 direction = (_shotTarget.transform.position - position).normalized;
            Projectile projectile = Runner.Spawn(_projectilePrefab, position, Quaternion.identity);
            projectile.Initialize(position, direction, speed, range, duration, layerMask);
        }

        #endregion
    }
}