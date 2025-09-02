using Fusion;
using System.Collections.Generic;
using UnityEngine;

namespace Tools.Admin
{
    [CreateAssetMenu(fileName = nameof(AdminSpawnLookup), menuName = nameof(Admin) + "/" + nameof(AdminSpawnLookup))]
    public class AdminSpawnLookup : ScriptableObject
    {
        public List<AdminSpawnGroup> spawnGroups = new List<AdminSpawnGroup>();

        /// <summary>
        /// Gets an admin object by id if found in the list
        /// Unoptimmized search, meant to be only used for testing
        /// </summary>
        /// <param name="networkBehaviour">prefab to spawn</param>
        /// <returns></returns>
        public bool TryGetPrefabById(string id, out NetworkBehaviour networkBehaviour)
        {
            networkBehaviour = null;
            AdminSpawnData data = null;

            foreach (AdminSpawnGroup group in spawnGroups)
            {         
                data = group.spawnData.Find(i => i.id == id);
              
                if (data != null)
                {
                    networkBehaviour = data.prefab;
                   return true;
                }
            }

            return false;
        }
    }
}