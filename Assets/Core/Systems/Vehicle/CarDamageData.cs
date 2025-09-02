using UnityEngine;

namespace Vehicle
{
    [CreateAssetMenu(fileName = "CarDamageData", menuName = "Car/CarDamageData")]
    public class CarDamageData : ScriptableObject
    {
        public AnimationCurve impactToDamage = AnimationCurve.Linear(0, 0, 10000, 100);
        public float damageMultiplier = 1f;

    }
}