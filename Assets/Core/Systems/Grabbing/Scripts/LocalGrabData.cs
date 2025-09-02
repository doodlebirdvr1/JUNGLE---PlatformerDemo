using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Interactions
{
    public class LocalGrabData : MonoBehaviour, IGrabData
    {
        public bool isValid { get; set; } = true;
        public bool isGrabbed { get; set; } = false;
    }
}