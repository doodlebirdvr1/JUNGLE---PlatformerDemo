using Fusion;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Interactions
{
    /// <summary>
    /// Data for <see cref="NetworkGrabbable"/> to allow the networking of states
    /// this class should contain any value that needs to be networked to reduce network behaviors
    /// </summary>
    public class NetworkGrabData : ValidableNetworkBehaviour, IStateAuthorityChanged, IGrabData
    {
        [Networked, OnChangedRender(nameof(IsGrabbedOnChangedRender))]
        public bool isGrabbed { get; set; }

        public delegate void IsGrabbedChangeHandler(bool isGrabbed);
        public delegate void StateAuthorityChangedHandler(NetworkGrabData grabData);
        public delegate void NetworkEventHandler();

        public event NetworkEventHandler OnSpawned;
        public event NetworkEventHandler OnDespawned;
        public event NetworkEventHandler OnFUN;

        public event IsGrabbedChangeHandler OnIsGrabbedChangedRender;
        public event StateAuthorityChangedHandler OnStateAuthorityChanged;

        public override void Spawned()
        {
            base.Spawned();
            OnSpawned?.Invoke();
        }

        public override void FixedUpdateNetwork()
        {
            base.FixedUpdateNetwork();
            OnFUN?.Invoke();
        }

        public override void Despawned(NetworkRunner runner, bool hasState)
        {
            OnDespawned?.Invoke();
            base.Despawned(runner, hasState);
        }

        public void IsGrabbedOnChangedRender()
        {
            OnIsGrabbedChangedRender?.Invoke(this);
        }

        public void IsGrabbedOnChangedFUN()
        {
            OnIsGrabbedChangedRender?.Invoke(this);
        }

        public void StateAuthorityChanged()
        {
            OnStateAuthorityChanged?.Invoke(this);
        }
    }
}