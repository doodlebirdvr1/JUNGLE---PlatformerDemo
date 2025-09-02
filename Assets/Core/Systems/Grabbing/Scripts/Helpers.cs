using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Interactions.Detectors
{
    public  static class Helpers 
    {
        /// <summary>
        ///Check if target position is in line of sight based on position angle and range
        /// </summary>
        /// <param name="center">Transfrom checking for line of sight</param>
        /// <param name="targetPosition">Position being checke</param>
        /// <param name="maxAngle">angle to be checked</param>
        /// <param name="range">Range to be checcked</param>
        /// <returns>true if target is in line of sight</returns>
        public static bool HasLineOfSight(Transform center, Vector3 targetPosition, float maxAngle, float range)
        {
            Vector3 difference = targetPosition - center.position;
            float cosAngle = Vector3.Dot(difference.normalized, center.forward);
            float angle = Mathf.Acos(cosAngle) * Mathf.Rad2Deg;

            return angle <= maxAngle && difference.magnitude <= range;
        }
    }
}