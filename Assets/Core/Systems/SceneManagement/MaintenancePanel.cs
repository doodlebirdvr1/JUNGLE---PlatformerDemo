using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MaintenancePanel : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI _text;

    public void SetMessage(string message)
    {
        _text.text = message;
    }
}
