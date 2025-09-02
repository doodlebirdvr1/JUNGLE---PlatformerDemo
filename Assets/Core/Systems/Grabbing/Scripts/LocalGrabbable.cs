using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Interactions
{
    public class LocalGrabbable : BasicGrabbable
    {
        [Header("Local Grabbable")]
        [SerializeField]
        private LocalGrabData _grabData;
        public override IGrabData grabData => _grabData;
    }
}