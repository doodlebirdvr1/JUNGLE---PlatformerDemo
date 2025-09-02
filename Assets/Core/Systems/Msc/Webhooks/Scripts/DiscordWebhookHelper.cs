using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

namespace Core.Systems.Webhooks
{
    public class DiscordWebhookHelper : MonoBehaviour
    {
        [Header("Paste your Discord webhook URL here (no extra spaces)")]
    [SerializeField] private string webhookUrl;

    [Tooltip("If true, automatically sends a test message when this GameObject awakes.")]
    [SerializeField] private bool sendTestOnAwake = true;

    // A small class that Unity's JsonUtility can serialize properly.
    [System.Serializable]
    private class DiscordMessage
    {
        public string content;
    }

    private void Awake()
    {
        if (sendTestOnAwake)
        {
            // Delay slightly so Unity's console can initialize
            StartCoroutine(DelayedTestSend());
        }
    }

    private IEnumerator DelayedTestSend()
    {
        yield return new WaitForSeconds(0.5f);
        SendMessage("🚀 Hello from DiscordWebhookSenderSimple!");
    }

    /// <summary>
    /// Call this to send a non-empty text to Discord.
    /// </summary>
    public void SendMessage(string message)
    {
        // 1) Trim and check for empty
        if (string.IsNullOrWhiteSpace(message))
        {
            Debug.LogWarning($"[DiscordSimple] ❗ Cannot send empty or whitespace message. Provided: \"{message}\"");
            return;
        }

        // 2) Validate webhookUrl
        if (string.IsNullOrWhiteSpace(webhookUrl))
        {
            Debug.LogError("[DiscordSimple] ❗ Webhook URL is empty—set it in the Inspector.");
            return;
        }
        if (!webhookUrl.StartsWith("https://discord.com/api/webhooks/"))
        {
            Debug.LogWarning($"[DiscordSimple] ⚠️ That URL doesn’t look like a Discord webhook:\n    {webhookUrl}");
        }

        // 3) Build a DiscordMessage and let JsonUtility handle the JSON formatting.
        var discordMsg = new DiscordMessage { content = message.Trim() };
        string json = JsonUtility.ToJson(discordMsg);

        Debug.Log($"[DiscordSimple] ▶️ Sending JSON:\n    {json}\n    to URL:\n    {webhookUrl}");
        StartCoroutine(PostToDiscord(json));
    }

    private IEnumerator PostToDiscord(string jsonPayload)
    {
        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonPayload);

        using (UnityWebRequest www = new UnityWebRequest(webhookUrl, "POST"))
        {
            www.uploadHandler = new UploadHandlerRaw(bodyRaw);
            www.downloadHandler = new DownloadHandlerBuffer();
            www.SetRequestHeader("Content-Type", "application/json");

            yield return www.SendWebRequest();

#if UNITY_2020_1_OR_NEWER
            bool hasError = (www.result == UnityWebRequest.Result.ConnectionError ||
                             www.result == UnityWebRequest.Result.ProtocolError);
#else
            bool hasError = (www.isNetworkError || www.isHttpError);
#endif

            if (hasError)
            {
                Debug.LogError($"[DiscordSimple] ❌ Error sending webhook: {www.error}\n" +
                               $"    HTTP Code: {www.responseCode}\n" +
                               $"    Body: {www.downloadHandler.text}");
            }
            else
            {
                // Discord returns 204 No Content on success
                Debug.Log($"[DiscordSimple] ✅ Webhook sent! HTTP {www.responseCode}");
            }
        }
    }
    }
}
