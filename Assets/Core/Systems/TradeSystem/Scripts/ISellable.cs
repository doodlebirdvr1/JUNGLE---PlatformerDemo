using Fusion;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TradeSystem
{
    public interface ISellable : ITradable
    {
        public NetworkObject NetworkObject { get; }
    }
}