using UnityEngine;

namespace MissionSystem
{
    public abstract class MissionSource : MonoBehaviour, IMissionSource
    {
        public abstract bool CanProvideMission();
    }
}