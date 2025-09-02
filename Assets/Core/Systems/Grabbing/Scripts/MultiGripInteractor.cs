using System;
using System.Collections;
using System.Collections.Generic;
using TradeSystem;
using UnityEngine;

namespace Interactions
{
    public class MultiGripInteractor<T> : DetectionHandler<T> where T : IDetectable
    {
        [field:SerializeField]
        public List<Grabber> grabbers { get; private set; }

    }
}