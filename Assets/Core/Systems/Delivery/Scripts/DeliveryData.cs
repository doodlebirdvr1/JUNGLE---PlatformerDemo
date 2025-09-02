using Fusion;
using Interactions;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DeliverySystem
{
    public class DeliveryData : ValidableNetworkBehaviour
    {
        [Networked, OnChangedRender(nameof(DeliveryStateChangedRender))]
        public DeliveryState state { get; set; }

        public delegate void DeliveryStateChangeHandler(DeliveryState state);
        public event DeliveryStateChangeHandler OnDeliveryStateChangedRender;


        public override void Spawned()
        {
            base.Spawned();
        }

        public override void FixedUpdateNetwork()
        {
            base.FixedUpdateNetwork();
        }

        public override void Despawned(NetworkRunner runner, bool hasState)
        {
            base.Despawned(runner, hasState);
        }

        public void DeliveryStateChangedRender()
        {
            OnDeliveryStateChangedRender?.Invoke(state);
        }
    }
}