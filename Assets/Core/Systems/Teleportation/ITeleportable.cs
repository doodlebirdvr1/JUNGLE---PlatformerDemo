using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Teleportation
{
    public interface ITeleportable 
    {
        public ITeleportationHandler teleportationHandler { get; }
        public void Teleport(Vector3 position);
    }
}