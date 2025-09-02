using Fusion;
using PlayerServices;
using PlayerServices.Players;
using UnityEngine;

namespace Tools.Admin
{
    public class AdminCommands : NetworkBehaviour
    {
        public static AdminCommands Instance;
        [SerializeField]
        private AdminSpawnLookup _spawnLookup;

        public override void Spawned()
        {
            base.Spawned();

            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Runner.Despawn(Object);
            }
        }

        #region GenerateObject

        public void GenerateObject(string id, Vector3 position)
        {
            RPC_GenerateObject(id, position, Runner.LocalPlayer);
        }

        [Rpc(sources: RpcSources.All, targets: RpcTargets.StateAuthority)]
        private void RPC_GenerateObject(string id, Vector3 position, PlayerRef inputAuth)
        {
            if (_spawnLookup.TryGetPrefabById(id, out NetworkBehaviour prefab))
            {
                Runner.Spawn(prefab, position, Quaternion.identity, inputAuth);
            }
        }

        [ContextMenu(nameof(RequestMasterClient))]
        public void RequestMasterClient()
        {
            RPC_RequestMasteClient(Runner.LocalPlayer);
        }

        [Rpc(sources: RpcSources.All, targets: RpcTargets.StateAuthority)]
        private void RPC_RequestMasteClient(PlayerRef newMasterClient)
        {
            Runner.SetMasterClient(newMasterClient);
        }

        [ContextMenu(nameof(KickPlayers))]
        public void KickPlayers()
        {
            if (GameServiceManager.TryGetService(out PlayerService playerService))
            {
                foreach (PlayerRef playerRef in Runner.ActivePlayers)

                    if (playerService.TryGetPlayerControllable(playerRef, out PlayerControllable playerControllable) && !playerControllable.HasInputAuthority)
                    {
                        playerControllable.KickPlayer();
                    }
            }
        }

        #endregion

    }
}