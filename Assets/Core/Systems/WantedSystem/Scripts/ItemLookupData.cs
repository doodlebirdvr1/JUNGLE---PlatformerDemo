using Fusion.XR.Shared.Grabbing;
using System;
using System.Collections;
using System.Collections.Generic;
using TradeSystem;
using UnityEngine;

namespace WantedSystem
{
    [Serializable]
    public class ItemLookupData
    {
        public Item item;
        public int wantedValue = 1;
        public int price = 0;
    }
}
