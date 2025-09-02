using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameServiceState
{
    public Action<string, string> OnGameServiceState;
    public void StartState(string State,string Service)
    {
        Debug.Log( "state "+State + " " + Service);
        OnGameServiceState?.Invoke(State, Service);
    }
    public void ErrorState(string State, string Service)
    {
        OnGameServiceState?.Invoke(State, Service);
    }
    public void DoneState(string State, string Service)
    {
        OnGameServiceState?.Invoke(State, Service);
    }
   

}
