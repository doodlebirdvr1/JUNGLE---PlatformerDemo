using Fusion;
using Fusion.Photon.Realtime;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Tools.SessionManagement
{
    [CreateAssetMenu(fileName = nameof(SessionConfig), menuName = nameof(SessionManagement) + "/" + nameof(SessionConfig))]
    public class SessionConfig : ScriptableObject
    {
        public string sessionName;
        public string sceneName;
        public int playerCount = 10;
        public PhotonAppSettings appSettings;
        public bool isRandomSessionSwitchActive = false;
    }
}