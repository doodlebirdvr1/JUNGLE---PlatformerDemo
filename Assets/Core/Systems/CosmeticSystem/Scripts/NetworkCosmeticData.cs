using Fusion;
using System;

namespace Core.Systems.CosmeticSystem
{
    public struct NetworkCosmeticData : INetworkInput
    {
        public NetworkString<_32> CosmeticID;
        public bool IsEquipping;
    }
} 