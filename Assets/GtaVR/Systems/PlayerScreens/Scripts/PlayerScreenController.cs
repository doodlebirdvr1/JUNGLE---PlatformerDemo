using UnityEngine;
using System;
using System.Collections.Generic;

public class PlayerScreenController : MonoBehaviour
{
    [SerializeField]
    private List<PlayerScreenIDPair> _screens = new List<PlayerScreenIDPair>();

    public void ShowScreen(PlayerScreenID playerScreenID, Action callback = null)
    {
        if (TryGetScreen(playerScreenID, out PlayerScreen screen))
        {
            screen.Show(callback);
        }
    }

    public void Hide(PlayerScreenID playerScreenID, Action callback = null)
    {
        if (TryGetScreen(playerScreenID, out PlayerScreen screen))
        {
            screen.Hide(callback);
        }
    }

    public bool TryGetScreen(PlayerScreenID id, out PlayerScreen screen)
    {
        PlayerScreenIDPair pair = _screens.Find(i => i.id == id);
        if (pair != null)
        {
            screen = pair.screen;
        }
        else
        {
            screen = null;
        }

        return (screen != null);
    }
}
