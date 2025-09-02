using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;
using PlayerServices;
using DG.Tweening;
using Core.Networking;
using PlayerServices.Players;

namespace GtaVR.Systems.PlayerScreens
{
    public class BustedSequence : MonoBehaviour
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
        
        [Header("Timing")]
        [SerializeField] private float initialDimDuration = 0.3f;
        [SerializeField] private float textDelay = 1f;
        [SerializeField] private float textFadeDuration = 0.3f;
        [SerializeField] private float moneyTextDelay = 0.5f;
        
        [Header("References")]
        [SerializeField] private PlayerControllable playerControllable;
        [SerializeField] private GameObject cellDoor;
        [SerializeField] private PlayerScreenController playerScreenController;
        
        private Sequence currentSequence;
        
        private void Start()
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

            // Find PlayerScreenController if not assigned
            if (playerScreenController == null)
            {
                playerScreenController = FindObjectOfType<PlayerScreenController>();
            }
        }

        private void OnDestroy()
        {
            // Kill any active tweens when the object is destroyed
            currentSequence?.Kill();
        }
        
        public void StartBustedSequence()
        {
            // Kill any existing sequence
            currentSequence?.Kill();
            
            // Create new sequence
            currentSequence = DOTween.Sequence();
            
            // Disable player control
            DisablePlayerControl();
            
            // Initial screen dim
            if (screenOverlay != null)
            {
                screenOverlay.gameObject.SetActive(true);
                currentSequence.Append(DOTween.To(() => screenOverlay.alpha, x => screenOverlay.alpha = x, 0.2f, initialDimDuration));
            }
            
            // Show "BUSTED" text
            if (bustedText != null)
            {
                bustedText.gameObject.SetActive(true);
                currentSequence.Append(DOTween.To(() => bustedText.alpha, x => bustedText.alpha = x, 1f, textFadeDuration));
            }
            
            // Play wah wah sound
            if (bustedAudio != null && wahWahSound != null)
            {
                currentSequence.AppendCallback(() => bustedAudio.PlayOneShot(wahWahSound));
            }
            
            // Wait before fade to black
            currentSequence.AppendInterval(textDelay);
            
            // Fade to black
            currentSequence.Append(DOTween.To(() => screenOverlay.alpha, x => screenOverlay.alpha = x, 1f, 0.3f));
            
            // Wait for teleport
            currentSequence.AppendInterval(0.5f);
            
            // Fade from black to dim
            currentSequence.Append(DOTween.To(() => screenOverlay.alpha, x => screenOverlay.alpha = x, 0.2f, 0.3f));
            
            // Wait before showing money loss text
            currentSequence.AppendInterval(moneyTextDelay);
            
            // Show money loss text
            if (moneyLossText != null)
            {
                moneyLossText.gameObject.SetActive(true);
                currentSequence.Append(DOTween.To(() => moneyLossText.alpha, x => moneyLossText.alpha = x, 1f, textFadeDuration));
            }
            
            // Play money loss sound
            if (moneyLossAudio != null && moneyLossSound != null)
            {
                currentSequence.AppendCallback(() => moneyLossAudio.PlayOneShot(moneyLossSound));
            }
            
            // Open cell door
            if (cellDoor != null)
            {
                // Trigger door opening animation
                // This will be implemented later
            }
            
            // Wait for door to open
            currentSequence.AppendInterval(1f);
            
            // Re-enable player control
            currentSequence.AppendCallback(EnablePlayerControl);
            
            // Fade out overlay
            currentSequence.Append(DOTween.To(() => screenOverlay.alpha, x => screenOverlay.alpha = x, 0f, 0.3f));
            
            // Clean up
            currentSequence.OnComplete(() => {
                if (screenOverlay != null) screenOverlay.gameObject.SetActive(false);
                if (bustedText != null) bustedText.gameObject.SetActive(false);
                if (moneyLossText != null) moneyLossText.gameObject.SetActive(false);
            });
        }
        
        private void DisablePlayerControl()
        {
            if (playerControllable != null)
            {
                foreach (var component in playerControllable.componentsToDisable)
                {
                    if (component != null)
                    {
                        component.enabled = false;
                    }
                }
            }
        }
        
        private void EnablePlayerControl()
        {
            if (playerControllable != null)
            {
                foreach (var component in playerControllable.componentsToDisable)
                {
                    if (component != null)
                    {
                        component.enabled = true;
                    }
                }
            }
        }
    }
} 