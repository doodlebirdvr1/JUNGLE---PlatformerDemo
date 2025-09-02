using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AI.Sensors
{
    /// <summary>
    /// information created by <see cref="ISensor"/> and managed by <see cref="DataProcessingCenter"/>, mainly used to feed the AI information for decision making
    /// </summary>
    [Serializable]
    public class Memory
    {
        public const int UNLIMITED_MEMORY_TIME = -1;
     
        public float timestamp;
        public bool isValid = true;
    }
}