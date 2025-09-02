using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SequencerSystem
{
    /// <summary>
    /// This is a temporary solution avoid making it worse if needed, refactor to a better solution
    /// </summary>
    public class Sequencer : MonoBehaviour
    {

        /// <summary>
        /// Once triggered a sequeence CANNOT be stopped
        /// </summary>
        /// <param name="sequences"></param>
        public void RunSequence(List<SequenceData> sequences)
        {
            StartCoroutine(PlaySequence(sequences));
        }

        private IEnumerator PlaySequence(List<SequenceData> sequences)
        {
            WaitForEndOfFrame waitForEndOfFrame = new WaitForEndOfFrame();
            float timer = 0;

            foreach (SequenceData sequence in sequences)
            {
                timer = sequence.waitBeforeTriggering;
                while (timer > 0)
                {
                    yield return waitForEndOfFrame;
                    timer -= Time.deltaTime;
                }

                sequence.action?.Invoke();
            }
        }
    }
}