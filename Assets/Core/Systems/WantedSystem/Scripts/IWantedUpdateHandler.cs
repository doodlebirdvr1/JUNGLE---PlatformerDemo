using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace WantedSystem
{
    public interface IWantedUpdateHandler 
    {
        public void UpdateMeter(int value);
        void ResetMeter();
        void UpdateMeterTimed(int meterLevelChange, float wantedTime);
        void UpdateMeterInSeconds(int value, float timer);
    }
}