using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class StateText : MonoBehaviour
{
    [SerializeField] private TMP_Text _debugText;
    private void Start()
    {
        GameServiceManager.gameServiceState.OnGameServiceState += GameServiceStateText;
    }
    private void OnDisable()
    {
        GameServiceManager.gameServiceState.OnGameServiceState -= GameServiceStateText;
    }
    void GameServiceStateText(string State, string Service)
    {
        _debugText.text = State + "-" + Service;
    }
}
