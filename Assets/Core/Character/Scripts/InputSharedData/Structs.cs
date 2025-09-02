using Fusion;

namespace Core.Shared
{
    [System.Serializable]
    public struct HandCommand : INetworkStruct
    {
        public float gripAxisCommand;
        public float triggerAxisCommand;
        public float thumbAxisCommand;
    }
}
