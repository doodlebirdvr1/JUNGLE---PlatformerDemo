using System.Collections;
using UnityEngine;

namespace WantedSystem
{
    public class WantedUpdateHandler : MonoBehaviour, IWantedUpdateHandler
    {
        [SerializeField]
        private WantedData _wantedData;

        public void UpdateMeter(int value)
        {
            if (_wantedData.isValid && _wantedData.HasStateAuthority)
            {
                _wantedData.meterLevel = Mathf.Clamp(_wantedData.meterLevel + value, IWanted.MIN_WANTED_LEVEL, IWanted.MAX_WANTED_LEVEL);
            }
        }

        public void ResetMeter()
        {
            _wantedData.meterLevel = IWanted.MIN_WANTED_LEVEL;
        }

        public void UpdateMeterTimed(int value, float timer)
        {
            UpdateMeter(value);
            StartCoroutine(ReduceMeterAfterTime(-value, timer));
        }

        private IEnumerator ReduceMeterAfterTime(int value, float delay)
        {
            yield return new WaitForSeconds(delay);

            UpdateMeter(value);
        }

        public void UpdateMeterInSeconds(int value, float timer)
        {
            StartCoroutine(Internal_UpdateMeterInSeconds(value, timer));
        }

        private IEnumerator Internal_UpdateMeterInSeconds(int value, float timer)
        {
            yield return new WaitForSeconds(timer);
            UpdateMeter(value);
        }
    }
}