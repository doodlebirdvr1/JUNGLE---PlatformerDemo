using DamageSystem;
using Interactions;
using System.Collections.Generic;
using UnityEngine;
using WantedSystem;

namespace AI.Sensors
{
    /// <summary>
    /// Detect data and creates memory based on the <see cref="VisualSensorData"/> parameters
    /// </summary>
    public class VisualSensor : MonoBehaviour, ISensor
    {
        private bool _enabled = false;
        private List<Memory> _memories = new List<Memory>();
        [SerializeField]
        private List<DetectionHandler<Character>> _detectionHandlers;
        #region ISensor

        public void Enable()
        {
            _enabled = true;
        }

        public void Clear()
        {
            _memories.Clear();
        }

        public void Disable()
        {
            _enabled = false;
        }

        public List<Memory> Scan()
        {
            Clear();

            foreach (DetectionHandler<Character> handler in _detectionHandlers)
            {
                if (handler.TryDetect(out Character character))
                {
                    _memories.Add(new CharacterMemory
                    {
                        character = character,
                        timestamp = Time.time,
                    });
                }
            }
            return _memories;

        }

        #endregion
    }
}