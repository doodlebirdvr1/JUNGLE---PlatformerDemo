using Cysharp.Threading.Tasks;
using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Fusion;
using Cosmetic;
using static Cosmetic.CosmeticDTO;

public static class LocalPlayerData
{

    #region Player Properties
    #region Properties
    private static string _playerName;
    public static string PlayerName { get { return _playerName; } set { _playerName = value; OnPlayerNameChanged?.Invoke(value); } }
    public static string PlayfabId { get; set; }
    public static string LastSessionName { get; set; }
    public static bool isPrivateSession = false;

    #endregion


    #region Callbacks 
    public static Action<string> OnPlayerNameChanged;
    #endregion
    #endregion

    #region Player Data
    public struct PlayerData
    {
        public string userID { get; private set; }
        public string userName { get; private set; }
        public string aliasName { get; private set; }
        public string playfabUserID { get; private set; }
        private string playerType { get; set; }
        public void SetPlayerData(string userID, string userName, string aliasName)
        {
            this.userID = userID;
            this.userName = userName;
            this.aliasName = aliasName;

        }
    }
    public static PlayerData playerData;

    #endregion
}
