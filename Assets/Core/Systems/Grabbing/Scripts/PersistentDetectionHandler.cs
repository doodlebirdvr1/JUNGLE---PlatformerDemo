using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Interactions
{
    public class PersistentDetectionHandler<T> : DetectionHandler<T> where T : IDetectable
    {
        public event DetectionEventHandler OnEntered;
        public event DetectionEventHandler OnExited;

        protected List<T> detected = new List<T>();
        protected T singularDetectionCache = default;

        public override bool TryDetectAll(out List<T> results)
        {
            if (base.TryDetectAll(out results))
            {
                EntryExitCheck(results);
                return true;
            }
            EntryExitCheck(results);
            return false;
        }

        /// <summary>
        /// <see cref="OnEntered"/> and <seealso cref="OnExited"/> are unreliable while using a single object detection as this doesn't guarantee it being out of range 
        /// </summary>
        /// <param name="result"></param>
        /// <returns></returns>
        public override bool TryDetect(out T result)
        {
            if (base.TryDetect(out result))
            {
                if (!(singularDetectionCache is null) && !singularDetectionCache.Equals(result))
                {
                    OnExited?.Invoke(singularDetectionCache);
                }
                else if (singularDetectionCache is null)
                {
                    singularDetectionCache = result;
                    OnEntered?.Invoke(result);
                }

                return true;
            }
            else if (!(singularDetectionCache is null))
            {
                OnExited?.Invoke(singularDetectionCache);
                singularDetectionCache = default;
            }

            return false;
        }

        protected void EntryExitCheck(List<T> currentlyInDetector)
        {

            for (int i = detected.Count - 1; i >= 0; i--)// (T cached in detected)
            {
                if (!currentlyInDetector.Contains(detected[i]))
                {
                    OnExited?.Invoke(detected[i]);
                    currentlyInDetector?.Remove(detected[i]);
                    detected.Remove(detected[i]);
                    continue;
                }
                currentlyInDetector?.Remove(detected[i]);
            }


            foreach (T entry in currentlyInDetector)
            {
                OnEntered?.Invoke(entry);
                detected.Add(entry);
            }
        }
    }
}