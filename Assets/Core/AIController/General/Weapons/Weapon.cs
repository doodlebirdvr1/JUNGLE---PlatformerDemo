using DamageSystem;
using LocationServices;
using PlayerServices.Players;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AI.Weapons
{
    public abstract class Weapon : MonoBehaviour
    {
        public bool isReady = false;
        [Header("Weapon")]
        [SerializeField]
        protected float cooldown = 2;
        protected Coroutine _coroutine;


        public abstract void Initialize();
        public abstract bool TryTriggerActivation();

        protected void StartCooldown()
        {
            isReady = false;
            if (_coroutine == null)
            {
                _coroutine = StartCoroutine(Cooldown());
            }
        }

        protected IEnumerator Cooldown()
        {
            yield return new WaitForSeconds(cooldown);
            isReady = true;
            _coroutine = null;
        }
    }
}