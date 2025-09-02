using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Interactions
{
    /// <summary>
    /// Data for <see cref="IGrabbable"/> to allow the use states for both local and networked objects
    /// </summary>
    public interface IGrabData
    {
        public bool isValid { get; set; }
        public bool isGrabbed { get; set; }
    }
}