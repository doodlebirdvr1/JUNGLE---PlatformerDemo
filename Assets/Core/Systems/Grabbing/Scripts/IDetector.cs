using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Interactions
{
    public interface IDetector
    {
        public bool TryGetColliders(out Collider[] targets);
    }
}