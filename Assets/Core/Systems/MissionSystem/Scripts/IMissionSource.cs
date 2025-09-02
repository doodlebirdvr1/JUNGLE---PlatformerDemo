using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MissionSystem
{
    public interface IMissionSource
    {
        public bool CanProvideMission();
    }
}