using UnityEngine;

namespace Core.Systems.Deeplinks
{
    public class DeeplinkService : MonoBehaviour
    {
        public string deeplinkDiscord = "https://discord.gg/3qHpuv4dTX";
        public void OpenDiscord()
        {
            Application.OpenURL(deeplinkDiscord);
        }
    }
}
