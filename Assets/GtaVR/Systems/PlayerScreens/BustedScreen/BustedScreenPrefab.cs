using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace GtaVR.Systems.PlayerScreens
{
    public class BustedScreenPrefab : MonoBehaviour
    {
        [Header("UI Elements")]
        [SerializeField] private CanvasGroup screenOverlay;
        [SerializeField] private TextMeshProUGUI bustedText;
        [SerializeField] private TextMeshProUGUI moneyLossText;
        
        [Header("Audio")]
        [SerializeField] private AudioSource bustedAudio;
        [SerializeField] private AudioSource moneyLossAudio;
        [SerializeField] private AudioClip wahWahSound;
        [SerializeField] private AudioClip moneyLossSound;

        private void Awake()
        {
            // Initialize UI elements
            if (screenOverlay != null)
            {
                screenOverlay.alpha = 0f;
                screenOverlay.gameObject.SetActive(false);
            }
            
            if (bustedText != null)
            {
                bustedText.alpha = 0f;
                bustedText.gameObject.SetActive(false);
            }
            
            if (moneyLossText != null)
            {
                moneyLossText.alpha = 0f;
                moneyLossText.gameObject.SetActive(false);
            }
        }

        public void Initialize(Transform playerHead)
        {
            // Position the screen in front of the player
            transform.position = playerHead.position + playerHead.forward * 2f;
            transform.rotation = Quaternion.LookRotation(transform.position - playerHead.position);
        }

        public CanvasGroup GetScreenOverlay() => screenOverlay;
        public TextMeshProUGUI GetBustedText() => bustedText;
        public TextMeshProUGUI GetMoneyLossText() => moneyLossText;
        public AudioSource GetBustedAudio() => bustedAudio;
        public AudioSource GetMoneyLossAudio() => moneyLossAudio;
        public AudioClip GetWahWahSound() => wahWahSound;
        public AudioClip GetMoneyLossSound() => moneyLossSound;
    }
} 