using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tools.Admin
{
    [Serializable]
    public class AdminSpawnGroup
    {
        public AdminSpawnType type;
        public List<AdminSpawnData> spawnData = new List<AdminSpawnData>();
    }
}