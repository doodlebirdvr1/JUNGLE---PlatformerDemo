using DG.Tweening;
using UnityEngine;

namespace GtaVR.Scripts.Utility
{
    public class TweenUtility
    {
        /// <summary>
        /// Animates a spawned item in a stylized arc and rotation, landing with natural cartoon-like motion.
        /// </summary>
        public static void PopOut(Transform target, Vector3 origin, float arcHeight = 1.25f, float arcSpread = 1f, float duration = 0.75f)
        {
            if (target == null)
                return;

            // Random horizontal direction in XZ
            Vector2 randomXZ = Random.insideUnitCircle.normalized * arcSpread;
            Vector3 horizontalDisplacement = new Vector3(randomXZ.x, 0f, randomXZ.y);
            Vector3 landingPosition = origin + horizontalDisplacement;
            landingPosition.y = origin.y;

            // Arc peak is halfway in XZ and up by arcHeight
            Vector3 peakPosition = origin + (horizontalDisplacement * 0.5f) + Vector3.up * arcHeight;

            // Define path
            Vector3[] path = new Vector3[] { origin, peakPosition, landingPosition };

            // Subtle, randomized Y-axis spin only
            float spin = Random.Range(180f, 540f);
            target.DORotate(new Vector3(0f, spin, 0f), duration, RotateMode.FastBeyond360);

            // Animate with a clean arc path
            target.DOPath(path, duration, PathType.CatmullRom)
                .SetEase(Ease.OutQuad)
                .SetOptions(false);
        }
    }
}