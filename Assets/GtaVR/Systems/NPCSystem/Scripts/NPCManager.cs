using System.Collections.Generic;
using AI;
using Fusion;

public class NPCManager : NetworkBehaviour
{
    public static NPCManager Instance;

    private struct RespawnEntry
    {
        public AIController npc;
        public float respawnTime;
    }

    private List<RespawnEntry> _pendingRespawns = new();

    private void Awake()
    {
        Instance = this;
    }

    public void RegisterNPCDeath(AIController npc, float delay)
    {
        _pendingRespawns.Add(new RespawnEntry
        {
            npc = npc,
            respawnTime = Runner.SimulationTime + delay
        });
    }

    public void UnregisterNPCDeath(AIController npc)
    {
        for (var i = 0; i < _pendingRespawns.Count; i++)
        {
            var pendingRespawn = _pendingRespawns[i];
            if (pendingRespawn.npc == npc)
            {
                _pendingRespawns.RemoveAt(i);
            }
        }
    }

    public override void FixedUpdateNetwork()
    {
        if (!HasStateAuthority)
            return;
        
        float now = Runner.SimulationTime;

        for (int i = _pendingRespawns.Count - 1; i >= 0; i--)
        {
            var entry = _pendingRespawns[i];
            if (now >= entry.respawnTime)
            {
                entry.npc.Revive();
            }
        }
    }
}