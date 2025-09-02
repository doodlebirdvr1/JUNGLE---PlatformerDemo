using UnityEngine;
using Interactions;
using TradeSystem;
using Core.Networking;
using Core.Systems.AudioSystem;
using TMPro;
using Core.Systems.CosmeticSystem;
using Core.Systems.Computer;
using NaughtyAttributes;
using PlayerServices;
using UnityEngine.AddressableAssets;
using System.Threading.Tasks;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.Serialization;
using Inventories;

namespace Cosmetic
{
    public enum CosmeticPurchaseState
    {
        CanBuy,
        CannotBuy,
        Owned
    }

    public class CosmeticInteractable : MonoBehaviour, IDetectable
    {
        [Header("Cosmetic Data")] public CosmeticsDataSo cosmeticData;

        [Header("UI Elements")] public TextMeshPro purchaseStateText;

        [Header("Audio Feedback")] private SoundManagerSo soundManagerSo;

        private PlayerInventoryComponent _playerInventoryComponent;
        private PlayerEconomyService _playerEconomyService;
        private float lastInteractionTime;
        private const float INTERACTION_COOLDOWN = 1f;
        private bool IsOnCooldown => Time.time - lastInteractionTime < INTERACTION_COOLDOWN;
        private CosmeticPurchaseState currentState = CosmeticPurchaseState.CanBuy;
        private AudioSource audioSource;

        public bool isCosmeticOwned = false;
        public bool isInitialized = false;

        #region Unity Events

        private async void Start()
        {
            gameObject.AddComponent<BoxCollider>().isTrigger = true;
            gameObject.GetComponent<BoxCollider>().size = gameObject.GetComponent<BoxCollider>().size * 0.75f;
            _playerInventoryComponent = gameObject.AddComponent<PlayerInventoryComponent>();

            // Try to get services
            if (GameServiceManager.TryGetService(out _playerEconomyService, OnServiceFound))
            {
                OnServiceFound(_playerEconomyService);
            }

            _playerInventoryComponent.ExecuteOrSubscribeToOnInitialize(OnInventoryReady);


            // Load SoundManagerSo
            await LoadSoundManager();
        }

        #endregion

        private void OnServiceFound(IService service)
        {
            if (service is PlayerEconomyService playerEconomy)
            {
                _playerEconomyService = playerEconomy;
            }
        }

        private void OnInventoryReady()
        {
            //Check if we already have the cosmetic
            //Accordingly set the owned state
            if (_playerInventoryComponent.inventory.HasItem(cosmeticData))
            {
                isCosmeticOwned = true;
                UpdatePurchaseState();
            }

        }

        private async Task LoadSoundManager()
        {
            try
            {
                var handle = Addressables.LoadAssetAsync<SoundManagerSo>("SoundManagerSo");
                await handle.Task;

                if (handle.Status == AsyncOperationStatus.Succeeded)
                {
                    soundManagerSo = handle.Result;
                    Debug.Log("[CosmeticInteractable] Successfully loaded SoundManagerSo");
                }
                else
                {
                    Debug.LogError("[CosmeticInteractable] Failed to load SoundManagerSo");
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[CosmeticInteractable] Error loading SoundManagerSo: {e.Message}");
            }
        }


        public void Initialize()
        {
            // Initialize audio source if not present
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
                audioSource.playOnAwake = false;
            }

            // Initially set state text to empty text
            purchaseStateText = GetComponentInParent<DisplayItem>().PurcaseStateText;
            purchaseStateText.text = "";

            isInitialized = true;
            Debug.Log("[CosmeticInteractable] Initialized");
        }

        public void Interact(CosmeticInteractor cosmeticInteractor)
        {
            if (!isInitialized)
            {
                Initialize();
            }

            if (IsOnCooldown) return;

            if (cosmeticInteractor.grabber.hand.LocalHardwareHand.isGrabbing)
            {
                if (string.IsNullOrEmpty(cosmeticData.cosmeticsID)) return;

                // Update state before processing interaction
                UpdatePurchaseState();

                switch (currentState)
                {
                    case CosmeticPurchaseState.Owned:
                        PlaySFX(soundManagerSo?.alreadyOwnedSfx);
                        SetCosmetic(cosmeticInteractor);
                        return;

                    case CosmeticPurchaseState.CannotBuy:
                        PlaySFX(soundManagerSo?.purchaseFailSfx);
                        return;

                    case CosmeticPurchaseState.CanBuy:
                        BuyCosmetic(cosmeticInteractor);
                        break;
                }

                lastInteractionTime = Time.time;
            }
        }

        public void OnInteractionExited(CosmeticInteractor cosmeticInteractor)
        {
        }


        void BuyCosmetic(CosmeticInteractor cosmeticInteractor)
        {
            // Process the purchase
            _playerEconomyService.DeductMoney(cosmeticData.cosmeticsPrice);
            SetCosmetic(cosmeticInteractor);
            PlaySFX(soundManagerSo?.purchaseSuccessSfx);
            isCosmeticOwned = true;
            currentState = CosmeticPurchaseState.Owned;
            UpdateUI("Owned");

            //Save the cosmetic to Backend
            _playerInventoryComponent.inventory.AddUserItem(cosmeticData);
        }


        void SetCosmetic(CosmeticInteractor cosmeticInteractor)
        {
            switch (cosmeticData.cosmeticType)
            {
                case CosmeticType.Hat:
                    cosmeticInteractor.NetworkedCosmeticData.SetHatCosmetic(cosmeticData.cosmeticsID);
                    break;
                case CosmeticType.Shirt:
                    cosmeticInteractor.NetworkedCosmeticData.SetShirtCosmetic(cosmeticData.cosmeticsID);
                    break;
                case CosmeticType.Eyes:
                    cosmeticInteractor.NetworkedCosmeticData.SetEyesCosmetic(cosmeticData.cosmeticsID);
                    break;
                case CosmeticType.Mouth:
                    cosmeticInteractor.NetworkedCosmeticData.SetMouthCosmetic(cosmeticData.cosmeticsID);
                    break;
                case CosmeticType.Badge:
                    cosmeticInteractor.NetworkedCosmeticData.SetBadgeCosmetic(cosmeticData.cosmeticsID);
                    break;
            }
        }

        private void UpdatePurchaseState()
        {
            if (string.IsNullOrEmpty(cosmeticData.cosmeticsID))
            {
                currentState = CosmeticPurchaseState.CannotBuy;
                UpdateUI("Invalid");
                return;
            }

            // Check if already owned
            if (isCosmeticOwned)
            {
                currentState = CosmeticPurchaseState.Owned;
                UpdateUI("Owned");
                return;
            }

            // Check if can afford
            if (_playerEconomyService != null && _playerEconomyService.GetCurrentMoney() >= cosmeticData.cosmeticsPrice)
            {
                currentState = CosmeticPurchaseState.CanBuy;
                UpdateUI("Buy");
            }
            else
            {
                currentState = CosmeticPurchaseState.CannotBuy;
                UpdateUI("Can't Buy");
            }
        }

        private void UpdateUI(string state)
        {
            if (purchaseStateText != null)
            {
                purchaseStateText.text = state;
            }
        }

        private void PlaySFX(AudioClip clip)
        {
            if (audioSource != null && clip != null)
            {
                audioSource.PlayOneShot(clip);
            }
        }

        public bool IsValid()
        {
            return !IsOnCooldown && isInitialized;
        }

        // Call this when player's money changes
        public void OnPlayerMoneyChanged()
        {
            UpdatePurchaseState();
        }
    }
}