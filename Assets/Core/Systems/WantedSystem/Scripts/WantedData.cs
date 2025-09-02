using Fusion;
using UnityEngine;

namespace WantedSystem
{
    public class WantedData : NetworkBehaviour
    {
        [Networked, OnChangedRender(nameof(MeterLevelOnChangeRender))]
        public int meterLevel { get; set; }

        public delegate void MeterLevelChangedHandler(int meterLevel);
        public event MeterLevelChangedHandler OnMeterLevelChanged;

        /// <summary>
        /// Local spawn validation to check if using network values outside of update, it's a protection against crashes when call happens before Spawn
        /// </summary>
        public bool isValid = false;

        public override void Spawned()
        {
            base.Spawned();
            isValid = true;
        }

        public override void Despawned(NetworkRunner runner, bool hasState)
        {
            isValid = false;
            base.Despawned(runner, hasState);
        }

        private void MeterLevelOnChangeRender()
        {
            OnMeterLevelChanged?.Invoke(meterLevel);
            Debug.Log("WANTED VALUE: " + meterLevel);

        }
    }
}