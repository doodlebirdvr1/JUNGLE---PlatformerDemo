using AI;
using Fusion;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MasteClientTracker : NetworkBehaviour
{
    [SerializeField]
    private AIController _controller;
    private PlayerRef currentMasterClient;
    public delegate void MasterClientChangeHandler(PlayerRef masterClient);
   public event MasterClientChangeHandler OnMasterClientChanged;

    public override void Spawned()
    {
        base.Spawned();
        if (Runner.IsSharedModeMasterClient)
        {
            currentMasterClient = Runner.LocalPlayer;
        }
        OnMasterClientChanged += Reiniitalize;
    }

    public override void Despawned(NetworkRunner runner, bool hasState)
    {
        OnMasterClientChanged -= Reiniitalize;
        base.Despawned(runner, hasState);
    }
    public override void FixedUpdateNetwork()
    {
        base.FixedUpdateNetwork();
        CheckMasterClient();
    }

    private void CheckMasterClient()
    {
        if (Runner.State == NetworkRunner.States.Running)
        {
            if (currentMasterClient == null && Runner.IsSharedModeMasterClient)
            {
                Debug.Log("Master Client changed");
                currentMasterClient = Runner.LocalPlayer;
                OnMasterClientChanged?.Invoke(currentMasterClient);

            }
            else if (currentMasterClient != Runner.LocalPlayer && Runner.IsSharedModeMasterClient)
            {
                Debug.Log("Master Client changed");
                currentMasterClient = Runner.LocalPlayer;
                OnMasterClientChanged?.Invoke(currentMasterClient);
            }
        }
    }

    private void Reiniitalize(PlayerRef playerRef)
    {
        if (Runner.IsSharedModeMasterClient)
        {
            _controller.Initialize(transform.position);
        }
    }
}
