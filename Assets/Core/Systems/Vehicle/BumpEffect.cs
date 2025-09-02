using Fusion;
using System.Collections;
using UnityEngine;
using System;
using System.Collections.Generic;
using DamageSystem;
using PlayerServices.Players;
using AI;
using PlayerServices;

namespace Vehicle
{
    public class BumpEffect : NetworkBehaviour, IBumpable, IStateAuthorityChanged
    {
        [SerializeField]
        private AudioPlayer _audioPlayer;
        [SerializeField]
        private bool _allowChangeAuthourity;

        private Rigidbody _rb;

        [Networked, OnChangedRender(nameof(OnBumped))]
        private bool _isbumped { get; set; }
        private bool _bumpOnchangeAuth;
        private Vector3 _target;
        private float _maxArcHeight;
        private Action _onAuthorityGained;

        private void Start()
        {
            _rb = GetComponent<Rigidbody>();

        }

        private void LocalBump(Vector3 target, float maxArcHeight, float damage, PlayerControllable playerControllable)
        {
            Debug.Log(target.y + " target y ");
            if (_isbumped || target.y < 0) return;

            StartCoroutine(BumpCoroutine(target, maxArcHeight, damage, playerControllable));

        }
        [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
        private void Rpc_Bump(Vector3 target, float maxArcHeight, float damage, PlayerControllable playerControllable)
        {
            if (_isbumped || target.y < 0) return;

            StartCoroutine(BumpCoroutine(target, maxArcHeight, damage, playerControllable));
        }

        private IEnumerator BumpCoroutine(Vector3 target, float maxArcHeight, float damage, PlayerControllable playerControllable)
        {

            _isbumped = true;
            _rb.linearVelocity = Vector3.zero;
            _rb.angularVelocity = Vector3.zero;

            Vector3 start = transform.position;
            Vector3 end = target + transform.position;

            Vector3 displacementXZ = new Vector3(end.x - start.x, 0, end.z - start.z);
            float verticalDistance = end.y - start.y;

            float gravity = Mathf.Abs(Physics.gravity.y);

            float timeToApex = Mathf.Sqrt(2 * maxArcHeight / gravity);

            float Vy = Mathf.Sqrt(2 * gravity * maxArcHeight);

            float timeFromApex = Mathf.Sqrt(2 * (maxArcHeight - verticalDistance) / gravity);
            float totalTime = timeToApex + timeFromApex;

            Vector3 Vxz = displacementXZ / totalTime;
            IDamageable damageable;
            if (totalTime > 0.05f && gameObject.TryGetComponent(out damageable))
            {
                damageable.TakeDamage(damage, Runner.LocalPlayer);
                Vector3 initialVelocity = new Vector3(Vxz.x, Vy, Vxz.z);
                _rb.linearVelocity = initialVelocity;
                if (damageable is IPushable pushable)
                {

                    pushable.Impulse(initialVelocity);
                }
                if (damageable is IIllegalTarget illegalTarget)
                {
                    illegalTarget.UpdateWantedValue(playerControllable);
                }
            }

            yield return new WaitForSeconds(totalTime + .5f);
            _isbumped = false;
        }

        public void Bump(Vector3 target, float maxArcHeight, float damage, PlayerControllable playerControllable)
        {
            if (!_allowChangeAuthourity)
            {
                Rpc_Bump(target, maxArcHeight, damage, playerControllable);
                return;
            }

            if (!HasStateAuthority)
            {
                _onAuthorityGained = () => LocalBump(target, maxArcHeight, damage, playerControllable);
                Object.RequestStateAuthority();
            }
            else
            {
                LocalBump(target, maxArcHeight, damage, playerControllable);
            }

        }
        public Rigidbody GetRigidbody()
        {
            return _rb;
        }

        bool Interactions.IDetectable.IsValid()
        {
            return !_isbumped;
        }

        public void StateAuthorityChanged()
        {
            _onAuthorityGained?.Invoke();
            _onAuthorityGained = null;
        }
        private void OnBumped()
        {
            if (!_isbumped) return;
            _audioPlayer.Play(transform.position);
        }
    }
}