using DamageSystem;
using Interactions;
using System.Collections;
using System.Collections.Generic;
using Fusion;
using UnityEngine;
using WantedSystem;

namespace AI.Sensors
{
    public class WantedDetectionHandler : DetectionHandler<Character>
    {
        [SerializeField]
        [Range(0, 10)]
        private int minimumWantedLevel;

        public override bool Validate(Character detectable)
        {
            return base.Validate(detectable) && detectable is IWanted wanted && wanted.meterLevel >= minimumWantedLevel;
        }
        
        public bool TryDetectSpecificCharacter(PlayerRef player, out Character result)
        {
            result = null;
            if (_detector.TryGetColliders(out Collider[] colliders))
            {
                foreach (Collider hit in colliders)
                {
                    if (hit.transform.TryGetComponent(out Character detectable))
                    {
                        if(detectable.Object.StateAuthority == player && Validate(detectable))
                        {
                            result = detectable;
                            Internal_OnDetected(result);
                            return true;
                        }
                    }
                        
                }
            }

            return false;
        }
    }
}