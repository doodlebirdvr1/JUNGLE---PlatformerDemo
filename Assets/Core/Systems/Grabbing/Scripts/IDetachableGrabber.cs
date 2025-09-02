using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Interactions
{
    public interface IDetachableGrabber : IGrabber
    {
        public Transform attachment { get; }
        public Vector3 physicalWorldPosition { get; }
        public Vector3 physicalLocalPosition { get; }
        public float detachDistance {  get; }
        public void ResetAttachment();
        public void DetachAttachment();
    }
}