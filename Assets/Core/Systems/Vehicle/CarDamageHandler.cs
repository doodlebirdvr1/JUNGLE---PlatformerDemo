using Fusion;
using System.Collections.Generic;
using UnityEngine;
using System;

namespace Vehicle
{
    public class CarDamageHandler : NetworkBehaviour
    {
        [Networked]
        private float _currentHp { get; set; }
        [Networked, OnChangedRender(nameof(OnStartSmoking))]
        private bool _smokeStarted { get; set; }

        [SerializeField]
        private CarDamageData defaultCarDamageData;

        [SerializeField]
        private List<DamageZoneSettings> _zoneSettings;

        [SerializeField]
        private ParticleSystem _smokeEffect;
        private CarController _carController;

        public event Action<float> OnCarDamaged;
        public override void Spawned()
        {
            base.Spawned();

            _carController = GetComponent<CarController>();

            if (HasStateAuthority)
            {
                _currentHp = LoadCurrentHp();

            }

            OnStartSmoking();
        }

        private float LoadCurrentHp()
        {
            float hp = _currentHp;
            if (_carController is PrivateCarController)
            {
                hp = CarHealthSaveManager.Load(_carController.CarType, _carController.HealthPoint);
                float hpPercent = hp / _carController.HealthPoint;
                OnCarDamaged?.Invoke(1 - hpPercent);
                if (!_smokeStarted && hpPercent <= 0.2f)
                {
                    _smokeStarted = true;
                }
                return hp;
            }
            return hp;
        }

        public void ApplyDamage(float damage)
        {
            if (_currentHp <= 0 || !HasStateAuthority)
                return;

            _currentHp -= damage;
            _currentHp = Mathf.Max(_currentHp, 0f);


            float hpPercent = _currentHp / _carController.HealthPoint;

            if (!_smokeStarted && hpPercent <= 0.2f)
            {
                _smokeStarted = true;
            }

            if (_currentHp <= 0f)
            {
                _carController.SetCarOnFire();
            }

            if (_carController is PrivateCarController)
            {
                CarHealthSaveManager.Save(_carController.CarType, _currentHp);
            }

            OnCarDamaged?.Invoke(1 - hpPercent);
        }
        public void ResetHp()
        {
            _currentHp = _carController.HealthPoint;

            if (_carController is PrivateCarController)
                CarHealthSaveManager.Save(_carController.CarType, _currentHp);
        }


        private void OnStartSmoking()
        {
            if (_smokeStarted && _smokeEffect != null)
            {
                _smokeEffect.Play();
            }
        }

        void OnCollisionEnter(Collision collision)
        {
            HashSet<Collider> processedColliders = new HashSet<Collider>();

            foreach (ContactPoint contact in collision.contacts)
            {
                Collider hitCollider = contact.thisCollider;

                if (processedColliders.Contains(hitCollider))
                    continue;

                processedColliders.Add(hitCollider);

                DamageZoneSettings zone = _zoneSettings.Find(z => z.collider == hitCollider);

                float impactForce = collision.impulse.magnitude;
                Debug.Log($"Impact Force {impactForce}");

                var curve = zone != null && zone.damageData != null
                    ? zone.damageData.impactToDamage
                    : defaultCarDamageData.impactToDamage;

                float minForce = curve.keys[0].time;
                float maxForce = curve.keys[curve.length - 1].time;

                float clampedForce = Mathf.Clamp(impactForce, minForce, maxForce);

                float damageMultiplier = zone != null ? zone.damageData.damageMultiplier : defaultCarDamageData.damageMultiplier;

                float baseDamage = curve.Evaluate(clampedForce);
                float totalDamage = baseDamage * damageMultiplier;

                if (totalDamage > 0f)
                {
                    ApplyDamage(totalDamage);
                    Debug.Log($"Collision with {hitCollider.name}  Damage: {totalDamage}");
                }
            }
        }

    }

    [Serializable]
    public class DamageZoneSettings
    {
        public string name;
        public Collider collider;
        public CarDamageData damageData;
    }
}