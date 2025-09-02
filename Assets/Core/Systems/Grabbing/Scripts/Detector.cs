using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Interactions
{
    /// <summary>
    /// Container meant to be serialized in unity
    /// </summary>
    public abstract class Detector : MonoBehaviour, IDetector
    {
        public abstract bool TryGetColliders(out Collider[] targets);
    }
}