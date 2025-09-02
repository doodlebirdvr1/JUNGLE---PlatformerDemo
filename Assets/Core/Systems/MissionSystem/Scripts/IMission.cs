using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MissionSystem
{
    public interface IMission
    {

        public void StartMission();
        public void EndMission();
        public bool IsValid();
    }
}