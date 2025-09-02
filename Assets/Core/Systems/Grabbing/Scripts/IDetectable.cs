using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Interactions
{
    /// <summary>
    /// interface detected by <see cref="DetectionHandler{T}"/> 
    /// </summary>
    public interface IDetectable
    {
        /// <summary>
        /// target is currently detectable
        /// </summary>
        /// <returns>target is a valid detection target</returns>
        public bool IsValid();
    }
}