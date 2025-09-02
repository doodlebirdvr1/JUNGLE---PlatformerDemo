using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class DiscordWebhookSender_Debug : MonoBehaviour
{
    [Header("Paste your Discord webhook URL here")]
    [SerializeField] private string webhookUrl;

    [Tooltip("If enabled, a test message fires in Awake()")]
    [SerializeField] private bool sendTestOnStart = true;

    private void Awake()
    {
        if (sendTestOnStart)
            StartCoroutine(DelayedTestSend());
    }

    private IEnumerator DelayedTestSend()
    {
        yield return new WaitForSeconds(0.5f);
        SendMessage("🚀 Test message from UnityWebhookSender_Debug");
    }

    /// <summary>
    /// Sends a plain-text message to Discord—only if it’s not empty or whitespace.
    /// </summary>
    public void SendMessage(string message)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            Debug.LogWarning($"[DiscordWebhook] ❗ Message is empty or whitespace, so I won’t send. Content: \"{message}\"");
            return;
        }

        if (string.IsNullOrWhiteSpace(webhookUrl))
        {
            Debug.LogError("[DiscordWebhook] ▶️ Webhook URL is empty—assign it in the Inspector.");
            return;
        }
        if (!webhookUrl.StartsWith("https://discord.com/api/webhooks/"))
        {
            Debug.LogWarning($"[DiscordWebhook] ▶️ That URL doesn’t look like a Discord webhook:\n    {webhookUrl}");
        }

        // Manually build JSON and escape quotes/backslashes in the content:
        string escaped = message.Replace("\\", "\\\\").Replace("\"", "\\\"");
        string json = "{\"content\":\"" + escaped + "\"}";

        Debug.Log($"[DiscordWebhook] ▶️ Sending payload to Discord:\n    \"{message}\"\n    JSON: {json}\n    URL: {webhookUrl}");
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
                Debug.LogError($"[DiscordWebhook] ❌ Error sending webhook: {www.error}\n" +
                               $"    Response Code: {www.responseCode}\n" +
                               $"    Body: {www.downloadHandler.text}");
            }
            else
            {
                Debug.Log($"[DiscordWebhook] ✅ Webhook sent! HTTP {www.responseCode}");
            }
        }
    }
}
