using UnityEngine;

public class QuickGUI : MonoBehaviour
{
    static string _text = "";
    static int _fontSize = 20;                 // default size
    static Color _textColor = Color.red;        // default color

    // Auto-create on load
    [RuntimeInitializeOnLoadMethod]
    static void Init()
    {
        var go = new GameObject("QuickGUI");
        DontDestroyOnLoad(go);
        go.AddComponent<QuickGUI>();
    }

    void OnGUI()
    {
        // create a style each frame so it picks up current settings
        GUIStyle style = new GUIStyle(GUI.skin.label)
        {
            fontSize = _fontSize
        };
        style.normal.textColor = _textColor;

        // height = style.lineHeight, or tweak the Rect height to your liking
        GUI.Label(new Rect(30, 30, Screen.width - 20, style.lineHeight), _text, style);
    }

    /// <summary>
    /// Show text with current color & size.
    /// </summary>
    public static void Show(string msg)
    {
        _text = msg;
    }

    /// <summary>
    /// Show text and override the color (size stays the same).
    /// </summary>
    public static void Show(string msg, Color color)
    {
        _textColor = color;
        _text = msg;
    }

    /// <summary>
    /// Change the text color for subsequent calls.
    /// </summary>
    public static void SetColor(Color c)
    {
        _textColor = c;
    }

    /// <summary>
    /// Change the font size for subsequent calls.
    /// </summary>
    public static void SetFontSize(int size)
    {
        _fontSize = size;
    }

    /// <summary>
    /// Clear the on‐screen text.
    /// </summary>
    public static void Clear()
    {
        _text = "";
    }
}
