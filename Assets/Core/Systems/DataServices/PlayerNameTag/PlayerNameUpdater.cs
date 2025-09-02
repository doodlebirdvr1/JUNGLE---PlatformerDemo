using TMPro;
using UnityEngine;
using Fusion;

public class PlayerNameUpdater : NetworkBehaviour
{
    [SerializeField] private TextMeshPro nameTagText;
    private NetworkPlayerDataHandler networkPlayerData;

    public override void Spawned()
    {
        base.Spawned();
        
        // Get NetworkPlayerData from parent NetworkRig
        networkPlayerData = GetComponentInParent<NetworkPlayerDataHandler>();
        
        if (networkPlayerData != null)
        {
            // Subscribe to name changes
            networkPlayerData.OnPlayerNameChanged += UpdateNameTag;
            
            // Set initial name
            if (nameTagText != null)
            {
                nameTagText.text = networkPlayerData.PlayerName;
            }
        }
        else
        {
            Debug.LogWarning("NetworkPlayerData not found in parent hierarchy!");
        }
    }

    public override void Despawned(NetworkRunner runner, bool hasState)
    {
        base.Despawned(runner, hasState);
        
        if (networkPlayerData != null)
        {
            networkPlayerData.OnPlayerNameChanged -= UpdateNameTag;
        }
    }

    public void UpdateNameTag(string newName)
    {
        if (nameTagText != null)
        {
            nameTagText.text = newName;
        }
    }
}
