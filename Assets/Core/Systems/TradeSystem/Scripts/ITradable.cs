using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TradeSystem
{
    public interface ITradable
    {
        public TradableData tradableData { get; }
    }
}