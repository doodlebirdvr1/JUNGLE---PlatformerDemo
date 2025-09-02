using LocationServices;
using NaughtyAttributes;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AI.Sensors
{
    public class RequestSensor : MonoBehaviour, ISensor
    {
        public List<Memory> memories = new List<Memory>();
        private bool isEnabled = true;

        public void Clear()
        {
            memories.Clear();
        }

        public void Disable()
        {
            isEnabled = false;

        }

        public void Enable()
        {
            isEnabled = true;
        }

        public List<Memory> Scan()
        {
            List<Memory> requests = new List<Memory>(memories);
            Clear();
            return requests;
        }

        public void RequestSupport(Vector3 requestedLocation, float additionalLifeTime = 0)
        {
            if (!isEnabled)
            {
                return;
            }

            RequestMemory memory = new RequestMemory();
            memory.requestedLocation = requestedLocation;
            memory.isValid = true;
            memory.timestamp = Time.time + additionalLifeTime;
            memories.Add(memory);
        }


        [Button]
        public void TestRequestSupport()
        {
            RequestSupport(transform.position);
        }
    }
}