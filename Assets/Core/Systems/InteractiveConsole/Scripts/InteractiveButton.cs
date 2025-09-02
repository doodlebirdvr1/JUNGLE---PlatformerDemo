using Interactions;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractiveButton : MonoBehaviour, IDetectable
{
    public delegate void ButtonEventHandler(string id);
    public event ButtonEventHandler OnButtonDown;
    public event ButtonEventHandler OnButtonUp;

    public string id;
    private bool _isValid = true;

    public bool IsValid()
    {
        return _isValid;
    }

    public void Press(InteractiveButtonInteractor interactor)
    {
        OnButtonDown?.Invoke(id);
    }

    public void Release(InteractiveButtonInteractor interactor)
    {
        OnButtonUp?.Invoke(id);
    }

    [ContextMenu(nameof(UpdateUIFromID))]
    private void UpdateUIFromID()
    {
        GetComponentInChildren<TMPro.TextMeshProUGUI>().text = id;
    }
}
