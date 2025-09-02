using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TextPlayerScreen : PlayerScreen
{
    private const string DATA_KEY = "[data]";
    [SerializeField]
    protected TextMeshProUGUI _text;
    [SerializeField]
    [Tooltip("Insert data by using " + DATA_KEY)]
    private string message = "";

    public void UpdateText(string text)
    {
        string result = message.Replace(DATA_KEY, text);
        _text.text = result;
    }
}
