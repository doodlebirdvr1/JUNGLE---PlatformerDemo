using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using WantedSystem;

namespace DeliverySystem
{
    public interface IDeliverable
    {
        public IDeliveryReceiver receiver { get; }
        public IItem item { get; }
        public float timer {  get; }
        public delegate void TimerUpdateHandler(float timer);
        public delegate void TimerExpiredHandler(IDeliverable deliverable);
        public delegate void InitializeHandler(IDeliverable deliverable);

        public event InitializeHandler OnInitialized;
        public event TimerUpdateHandler OnTimerUpdated;

        public void Initialize();
    }
}