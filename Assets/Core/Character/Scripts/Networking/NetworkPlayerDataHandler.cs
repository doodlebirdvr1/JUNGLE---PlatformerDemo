using Cysharp.Threading.Tasks;
using Fusion;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NetworkPlayerDataHandler : NetworkBehaviour
{
    #region PlayerName properties
    [Networked, OnChangedRender(nameof(PlayerNameOnChangedRender))]
    public string PlayerName { get; set; }
    public delegate void PlayerNameChangedHandler(string playerName);
    public event PlayerNameChangedHandler OnPlayerNameChanged;

    #endregion




    /// <summary>
    /// Local spawn validation to check if using network values outside of update, it's a protection against crashes when call happens before Spawn
    /// </summary>
    public bool isValid = false;

    public override void Spawned()
    {
        base.Spawned();
        isValid = true;
    }

    public override void Despawned(NetworkRunner runner, bool hasState)
    {
        isValid = false;
        base.Despawned(runner, hasState);
    }

    #region Player Name Methods

    private void PlayerNameOnChangedRender()
    {
        if (isValid)
        {
            OnPlayerNameChanged?.Invoke(PlayerName);
        }
    }

    // Add RPC to set player name
    [Rpc(sources: RpcSources.All, targets: RpcTargets.StateAuthority)]
    public void RPC_SetPlayerName(string newName)
    {
        PlayerName = newName;
    }

    #endregion


}
