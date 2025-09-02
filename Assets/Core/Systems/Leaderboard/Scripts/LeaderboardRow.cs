using PlayerServices.Players;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LeaderboardRow : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI _nameText;
    [SerializeField]
    private TextMeshProUGUI _scoreText;

    public PlayerControllable playerControllable;
    public float score = 0;
    [SerializeField]
    private string _scoreUnit = "$";
    public delegate void ScoreUpdateHandler();
    public ScoreUpdateHandler OnScoreUpdated;

    public void Initialize(PlayerControllable playerControllable)
    {
        this.playerControllable = playerControllable;
        playerControllable._networkPlayerData.OnPlayerNameChanged += UpdateName;
        playerControllable.playerEconomy.OnMoneyChanged += UpdateScore;

        //if information was already sent update 
        UpdateScore(playerControllable.playerEconomy.Money);
        UpdateName(playerControllable._networkPlayerData.PlayerName);
    }

    private void UpdateName(string name)
    {
        _nameText.text = name;
    }

    private void UpdateScore(float score)
    {
        this.score = score;
        _scoreText.text = score.ToString()+" "+_scoreUnit;
        OnScoreUpdated?.Invoke();
    }

    public void Clear()
    {
        playerControllable._networkPlayerData.OnPlayerNameChanged -= UpdateName;
        playerControllable.playerEconomy.OnMoneyChanged -= UpdateScore;
    }
}
