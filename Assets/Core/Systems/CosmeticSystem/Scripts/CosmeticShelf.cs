using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using Cosmetic;
using UnityEngine.Serialization;

namespace Core.Systems.CosmeticSystem
{
    public class CosmeticShelf : MonoBehaviour
    {
        [Header("Shelf Configuration")]
        [SerializeField] GameObject itemDisplayShirtPrefab;
        [SerializeField] GameObject itemDisplayEyesPrefab;
        [SerializeField] GameObject itemDisplayMouthPrefab;
        
        [SerializeField]
        private CosmeticsDataSo[] displayCosmeticsData;
        
        [SerializeField] private DisplayItem[] displayPoints;
        [SerializeField] private float rotationSpeed = 30f;
        [SerializeField] private float itemScaleMultiplier = 30f;
        [SerializeField] private Vector3 itemRotationMultiplier = Vector3.zero; 

        private GameObject[] displayedItems;
        private int currentDisplayIndex = -1;
        private bool isInitialized = false;

        private void Start()
        {
            InitializeShelf().Forget();
        }

        private async UniTaskVoid InitializeShelf()
        {
            if (displayCosmeticsData == null || displayCosmeticsData.Length == 0 || displayPoints == null ||
                displayPoints.Length == 0)
            {
                Debug.LogError("CosmeticShelf: Missing display items or display points!");
                return;
            }

            if (displayCosmeticsData.Length != displayPoints.Length)
            {
                Debug.LogError("CosmeticShelf: Number of display items must match number of display points!");
                return;
            }

            displayedItems = new GameObject[displayCosmeticsData.Length];
            await SpawnDisplayItems();
            isInitialized = true;
        }

        private async UniTask SpawnDisplayItems()
        {
            for (int i = 0; i < displayCosmeticsData.Length; i++)
            {
                await SpawnDisplayItemAsync(displayCosmeticsData[i], displayPoints[i], i);
            }
        }

        private async UniTask SpawnDisplayItemAsync(
            CosmeticsDataSo cosmeticItemData,
            DisplayItem displayItem,
            int index,
            CancellationToken ct = default)
        {
            if (cosmeticItemData is null) throw new ArgumentNullException(nameof(cosmeticItemData));
            if (displayItem is null) throw new ArgumentNullException(nameof(displayItem));

            switch (cosmeticItemData.cosmeticType)
            {
                case CosmeticType.Hat:
                    await SpawnHatDisplayItemAsync(cosmeticItemData, displayItem, index, ct);
                    break;

                case CosmeticType.Shirt:
                    await SpawnShirtDisplayItemAsync(cosmeticItemData, displayItem, index, ct);
                    break;

                case CosmeticType.Eyes:
                    await SpawnEyesDisplayItemAsync(cosmeticItemData, displayItem, index, ct);
                    break;

                case CosmeticType.Mouth:
                    await SpawnMouthDisplayItemAsync(cosmeticItemData, displayItem, index, ct);
                    break;
                
                case CosmeticType.Badge:
                    await SpawnBadgeDisplayItemAsync(cosmeticItemData, displayItem, index, ct);
                    break;

                default:
                    Debug.LogWarning($"Unsupported cosmetics type: {cosmeticItemData.cosmeticType}");
                    break;
            }
        }

        private async UniTask SpawnHatDisplayItemAsync(
            CosmeticsDataSo cosmeticItemData,
            DisplayItem displayItem,
            int index,
            CancellationToken ct = default)
        {
            // ── validation ───────────────────────────────────────────────────────────────
            if (cosmeticItemData is null) throw new ArgumentNullException(nameof(cosmeticItemData));
            if (displayItem is null) throw new ArgumentNullException(nameof(displayItem));
            if (cosmeticItemData.cosmeticsPrefab == null)
            {
                Debug.LogError("Hat prefab reference is missing.");
                return;
            }

            // ── instantiation ────────────────────────────────────────────────────────────
            AsyncOperationHandle<GameObject> handle = default;

            try
            {
                handle = cosmeticItemData.cosmeticsPrefab.InstantiateAsync(displayItem.DisplayPoint);
                await handle.ToUniTask(Progress.Create<float>(_ => { }), cancellationToken: ct);

                if (handle.Status != AsyncOperationStatus.Succeeded)
                {
                    Debug.LogError($"Failed to load hat prefab for {cosmeticItemData.name}");
                    return;
                }

                // ── set-up ───────────────────────────────────────────────────────────────
                GameObject hat = handle.Result;
                displayedItems[index] = hat;

                // Transform
                hat.transform.localPosition = Vector3.zero;
                hat.transform.localRotation = Quaternion.identity;
                hat.transform.localScale = Vector3.one * itemScaleMultiplier;

                // Continuous rotation
                var rotator = hat.AddComponent<ItemRotator>();
                rotator.rotationSpeed = rotationSpeed;

                // UI
                UpdateDisplayPointUI(index, cosmeticItemData);

                // Inserting Cosmetic metadata
                var interactable = hat.GetComponentInChildren<CosmeticInteractable>();
                if (interactable != null)
                {
                    interactable.cosmeticData = cosmeticItemData;
                    interactable.Initialize();
                }
                else
                {
                    Debug.LogWarning($"CosmeticInteractable not found on {hat.name}");
                }
            }
            catch (OperationCanceledException)
            {
                // Expected when the CancellationToken is triggered.
                Debug.Log("Hat display spawn cancelled.");
                if (handle.IsValid()) Addressables.Release(handle);
            }
        }

        /// <summary>Spawns a shirt prefab at the given display point.</summary>
        private async UniTask SpawnShirtDisplayItemAsync(
            CosmeticsDataSo cosmeticItemData,
            DisplayItem displayItem,
            int index,
            CancellationToken ct = default)
        {
            // ── validation ───────────────────────────────────────────────────────────────
            if (cosmeticItemData is null) throw new ArgumentNullException(nameof(cosmeticItemData));
            if (displayItem is null) throw new ArgumentNullException(nameof(displayItem));
            if (cosmeticItemData.cosmeticsPrefab == null)
            {
                Debug.LogError("Shirt prefab reference is missing.");
                return;
            }

            //Since this is Shirt, we will first instantiate the Shirt showcase prefab
            GameObject shirtShowcaseGameobject = Instantiate(itemDisplayShirtPrefab, Vector3.zero, Quaternion.identity,
                displayItem.DisplayPoint);
            shirtShowcaseGameobject.transform.localPosition = Vector3.zero;
            shirtShowcaseGameobject.transform.localRotation = Quaternion.identity;
            displayedItems[index] = shirtShowcaseGameobject;

            shirtShowcaseGameobject.GetComponent<MeshRenderer>().material = cosmeticItemData.cosmeticsSkinMaterial;

            // (Optional) continuous rotation—comment out if shirts shouldn't spin.
            var rotator = shirtShowcaseGameobject.AddComponent<ItemRotator>();
            rotator.rotationSpeed = rotationSpeed;

            UpdateDisplayPointUI(index, cosmeticItemData);

            var interactable = shirtShowcaseGameobject.GetComponentInChildren<CosmeticInteractable>();
            if (interactable != null)
            {
                interactable.cosmeticData = cosmeticItemData;
                interactable.Initialize();
            }
            else
            {
                Debug.LogWarning($"CosmeticInteractable not found on {shirtShowcaseGameobject.name}");
            }
        }

        private async UniTask SpawnEyesDisplayItemAsync(
            CosmeticsDataSo cosmeticItemData,
            DisplayItem displayItem,
            int index,
            CancellationToken ct = default)
        {
            // ── validation ───────────────────────────────────────────────────────────────
            if (cosmeticItemData is null) throw new ArgumentNullException(nameof(cosmeticItemData));
            if (displayItem is null) throw new ArgumentNullException(nameof(displayItem));
            if (cosmeticItemData.cosmeticsPrefab == null)
            {
                Debug.LogError("Eyes prefab reference is missing.");
                return;
            }

            // ── instantiation ────────────────────────────────────────────────────────────
            AsyncOperationHandle<GameObject> handle = default;

            try
            {
                handle = cosmeticItemData.cosmeticsPrefab.InstantiateAsync(displayItem.DisplayPoint);
                await handle.ToUniTask(Progress.Create<float>(_ => { }), cancellationToken: ct);

                if (handle.Status != AsyncOperationStatus.Succeeded)
                {
                    Debug.LogError($"Failed to load eyes prefab for {cosmeticItemData.name}");
                    return;
                }

                // ── set-up ───────────────────────────────────────────────────────────────
                GameObject eyes = handle.Result;
                displayedItems[index] = eyes;

                // Transform
                eyes.transform.localPosition = Vector3.zero;
                eyes.transform.localRotation = Quaternion.identity;
                eyes.transform.localScale = Vector3.one * itemScaleMultiplier;

                // Continuous rotation
                var rotator = eyes.AddComponent<ItemRotator>();
                rotator.rotationSpeed = rotationSpeed;

                // UI
                UpdateDisplayPointUI(index, cosmeticItemData);

                // Inserting Cosmetic metadata
                var interactable = eyes.GetComponentInChildren<CosmeticInteractable>();
                if (interactable != null)
                {
                    interactable.cosmeticData = cosmeticItemData;
                    interactable.Initialize();
                }
                else
                {
                    Debug.LogWarning($"CosmeticInteractable not found on {eyes.name}");
                }
            }
            catch (OperationCanceledException)
            {
                Debug.Log("Eyes display spawn cancelled.");
                if (handle.IsValid()) Addressables.Release(handle);
            }
        }

        private async UniTask SpawnMouthDisplayItemAsync(
            CosmeticsDataSo cosmeticItemData,
            DisplayItem displayItem,
            int index,
            CancellationToken ct = default)
        {
            // ── validation ───────────────────────────────────────────────────────────────
            if (cosmeticItemData is null) throw new ArgumentNullException(nameof(cosmeticItemData));
            if (displayItem is null) throw new ArgumentNullException(nameof(displayItem));
            if (cosmeticItemData.cosmeticsPrefab == null)
            {
                Debug.LogError("Mouth prefab reference is missing.");
                return;
            }

            // ── instantiation ────────────────────────────────────────────────────────────
            AsyncOperationHandle<GameObject> handle = default;

            try
            {
                handle = cosmeticItemData.cosmeticsPrefab.InstantiateAsync(displayItem.DisplayPoint);
                await handle.ToUniTask(Progress.Create<float>(_ => { }), cancellationToken: ct);

                if (handle.Status != AsyncOperationStatus.Succeeded)
                {
                    Debug.LogError($"Failed to load mouth prefab for {cosmeticItemData.name}");
                    return;
                }

                // ── set-up ───────────────────────────────────────────────────────────────
                GameObject mouth = handle.Result;
                displayedItems[index] = mouth;

                // Transform
                mouth.transform.localPosition = Vector3.zero;
                mouth.transform.localRotation = Quaternion.identity;
                mouth.transform.localScale = Vector3.one * itemScaleMultiplier;

                // Continuous rotation
                var rotator = mouth.AddComponent<ItemRotator>();
                rotator.rotationSpeed = rotationSpeed;

                // UI
                UpdateDisplayPointUI(index, cosmeticItemData);

                // Inserting Cosmetic metadata
                var interactable = mouth.GetComponentInChildren<CosmeticInteractable>();
                if (interactable != null)
                {
                    interactable.cosmeticData = cosmeticItemData;
                    interactable.Initialize();
                }
                else
                {
                    Debug.LogWarning($"CosmeticInteractable not found on {mouth.name}");
                }
            }
            catch (OperationCanceledException)
            {
                Debug.Log("Mouth display spawn cancelled.");
                if (handle.IsValid()) Addressables.Release(handle);
            }
        }
        
          private async UniTask SpawnBadgeDisplayItemAsync(
            CosmeticsDataSo cosmeticItemData,
            DisplayItem displayItem,
            int index,
            CancellationToken ct = default)
        {
            // ── validation ───────────────────────────────────────────────────────────────
            if (cosmeticItemData is null) throw new ArgumentNullException(nameof(cosmeticItemData));
            if (displayItem is null) throw new ArgumentNullException(nameof(displayItem));
            if (cosmeticItemData.cosmeticsPrefab == null)
            {
                Debug.LogError("Mouth prefab reference is missing.");
                return;
            }

            // ── instantiation ────────────────────────────────────────────────────────────
            AsyncOperationHandle<GameObject> handle = default;

            try
            {
                handle = cosmeticItemData.cosmeticsPrefab.InstantiateAsync(displayItem.DisplayPoint);
                await handle.ToUniTask(Progress.Create<float>(_ => { }), cancellationToken: ct);

                if (handle.Status != AsyncOperationStatus.Succeeded)
                {
                    Debug.LogError($"Failed to load mouth prefab for {cosmeticItemData.name}");
                    return;
                }

                // ── set-up ───────────────────────────────────────────────────────────────
                GameObject badge = handle.Result;
                displayedItems[index] = badge;

                // Transform
                badge.transform.localPosition = Vector3.zero;
                badge.transform.localRotation = Quaternion.identity;
                badge.transform.localScale = Vector3.one * itemScaleMultiplier;

                // Continuous rotation
                //todo
                //do not use get component if possible
                var rotator = badge.GetComponentInChildren<CosmeticInteractable>().gameObject.AddComponent<ItemRotator>();
                rotator.rotationSpeed = rotationSpeed;
                badge.GetComponentInChildren<CosmeticInteractable>().gameObject.transform.localRotation = Quaternion.Euler(itemRotationMultiplier);

                // UI
                UpdateDisplayPointUI(index, cosmeticItemData);

                // Inserting Cosmetic metadata
                var interactable = badge.GetComponentInChildren<CosmeticInteractable>();
                if (interactable != null)
                {
                    interactable.cosmeticData = cosmeticItemData;
                    interactable.Initialize();
                }
                else
                {
                    Debug.LogWarning($"CosmeticInteractable not found on {badge.name}");
                }
            }
            catch (OperationCanceledException)
            {
                Debug.Log("Mouth display spawn cancelled.");
                if (handle.IsValid()) Addressables.Release(handle);
            }
        }

        private void UpdateDisplayPointUI(int index, CosmeticsDataSo itemData)
        {
            if (index < 0 || index >= displayPoints.Length) return;

            var displayPoint = displayPoints[index];

            if (displayPoint.NameText != null)
                displayPoint.NameText.text = itemData.cosmeticsName;

            if (displayPoint.PriceText != null)
                displayPoint.PriceText.text = $"${itemData.cosmeticsPrice}";

            if (displayPoint.TypeText != null)
                displayPoint.TypeText.text = itemData.cosmeticType.ToString();
        }

        public void ShowItemInfo(int index)
        {
            if (!isInitialized || index < 0 || index >= displayCosmeticsData.Length) return;

            currentDisplayIndex = index;
            var displayPoint = displayPoints[index];

            if (displayPoint.InfoPanel != null)
            {
                displayPoint.InfoPanel.SetActive(true);
            }
        }

        public void HideItemInfo(int index)
        {
            if (index < 0 || index >= displayPoints.Length) return;

            var displayPoint = displayPoints[index];
            if (displayPoint.InfoPanel != null)
            {
                displayPoint.InfoPanel.SetActive(false);
            }
        }

        private void OnDestroy()
        {
            // Clean up displayed items
            if (displayedItems != null)
            {
                foreach (var item in displayedItems)
                {
                    if (item != null)
                    {
                        Addressables.ReleaseInstance(item);
                    }
                }
            }
        }
    }

    // Helper component for rotating displayed items
    public class ItemRotator : MonoBehaviour
    {
        public float rotationSpeed = 30f;

        private void Update()
        {
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
        }
    }
}