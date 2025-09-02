using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Interactions
{
    /// <summary>
    /// Base interface for a grabbable,  part of the <see cref="Interactions"/> system, mainly used with <see cref="IGrabber"/>
    /// </summary>
    public interface IGrabbable : IDetectable
    {
        public bool CanInteract();

        public void Grab(IGrabber grabber);
        public void Release(Vector3 velocity, Vector3 angularVelocity);
    }
}