using AI.Sensors;
using Characters;
using DamageSystem;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


namespace AI
{
    /// <summary>
    /// Data processing for all AI sensors, create a list of memories along with the selection of targets for decision making <see cref="AIBehaviorTreeBuilder"/>
    /// </summary>
    public class DataProcessingCenter : MonoBehaviour
    {
        [SerializeField]
        private AIData _AIData;
        [SerializeField, Tooltip("Auto refresh data based on an interval")]
        private bool _autoRefresh = false;
        private List<ISensor> _sensors = new List<ISensor>();
        [SerializeField]
        private List<Memory> memories = new List<Memory>();
        private Character selectedHostileTarget;
        private RequestMemory supportRequest;

        private void Awake()
        {
            _sensors = GetComponentsInChildren<ISensor>().ToList();
            foreach (ISensor sensor in _sensors)
            {
                sensor.Enable();
            }

            if (_autoRefresh)
            {
                StartCoroutine(Tick());
            }
        }

        /// <summary>
        /// Clear expired memories and pull data from sensors
        /// </summary>
        public void RefreshData()
        {
            selectedHostileTarget = null;
            supportRequest = null;

            //update memories through sensors
            foreach (ISensor sensor in _sensors)
            {
                memories.AddRange(sensor.Scan());
            }

            for (int i = memories.Count - 1; i >= 0; i--)
            {
                //Check memory validity
                if (!ValidateMemory(memories[i]))
                {
                    memories.RemoveAt(i);
                    continue;
                }

                //select best request for assitance
                if (memories[i] is RequestMemory requestMemory)
                {
                    supportRequest = requestMemory;

                }

                //select best target
                if (memories[i] is CharacterMemory characterMemory)
                {
                    if (characterMemory.character.faction != _AIData.faction)
                    {
                        selectedHostileTarget = characterMemory.character;
                    }
                }
            }
        }

        /// <summary>
        /// Clear all memories
        /// </summary>
        public void ClearMemories()
        {
            memories.Clear();
        }

        /// <summary>
        /// get the best hostile target based on a selection algorithm
        /// </summary>
        /// <param name="character">the target</param>
        /// <returns>if a target is available</returns>
        public bool TryGetHostileTarget(out Character character)
        {
            character = selectedHostileTarget;
            return character != null;
        }

        public bool TryGetSupportRequests(out Vector3 requestLocation)
        {
            if (supportRequest == null)
            {
                requestLocation = Vector3.zero;
                return false;
            }

            requestLocation = supportRequest.requestedLocation;
            return requestLocation != null;
        }
        /// <summary>
        /// Check the validity of a memory for removal before processing
        /// </summary>
        private bool ValidateMemory(Memory memory)
        {
            //somehow the character was destroyed
            if (memory is CharacterMemory characterMemory)
            {
                if (characterMemory.character == null)
                {
                    return false;
                }
            }
            return memory.isValid && (memory.timestamp == Memory.UNLIMITED_MEMORY_TIME || (Time.time - memory.timestamp) < _AIData.memoryLifetime);
        }

        /// <summary>
        /// allow running the data processing independently
        /// </summary>
        /// <returns></returns>
        private IEnumerator Tick()
        {
            while (_autoRefresh)
            {
                RefreshData();
                yield return new WaitForSeconds(_AIData.reactionTime);
            }
        }
    }
}