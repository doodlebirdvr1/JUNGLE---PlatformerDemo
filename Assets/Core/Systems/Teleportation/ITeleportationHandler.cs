using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Teleportation
{
    public interface ITeleportationHandler
    {
        public void Teleport(Vector3 position);
        public void DelayedTeleport(float delay, Vector3 position, Action callback = null);

    }
}