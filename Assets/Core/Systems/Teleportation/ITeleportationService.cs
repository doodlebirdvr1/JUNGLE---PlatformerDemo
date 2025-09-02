using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Teleportation
{
    public interface ITeleportationService : IService
    {
        public void Teleportation(ITeleportable teleportable);
    }
}