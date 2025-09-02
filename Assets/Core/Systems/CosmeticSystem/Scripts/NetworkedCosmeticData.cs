using System;
using Fusion;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Cosmetic;
using System.Threading.Tasks;
using PlayerServices;
using PlayerServices.Players;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.Serialization;

namespace Core.Systems.CosmeticSystem
{
    public class NetworkedCosmeticData : NetworkBehaviour
    {
        #region Networked Properties
        [Networked, OnChangedRender(nameof(OnCosmeticHatIDChanged))]
        public NetworkString<_32> HatCosmeticID { get; set; }

        [Networked, OnChangedRender(nameof(OnCosmeticShirtIDChanged))]
        public NetworkString<_32> ShirtCosmeticID { get; set; }

        [Networked, OnChangedRender(nameof(OnCosmeticEyesIDChanged))]
        public NetworkString<_32> EyesCosmeticID { get; set; }

        [Networked, OnChangedRender(nameof(OnCosmeticMouthIDChanged))]
        public NetworkString<_32> MouthCosmeticID { get; set; }
        
        
        [Networked, OnChangedRender(nameof(OnCosmeticBadgeIDChanged))]
        public NetworkString<_32> BadgeCosmeticID { get; set; }
        #endregion

        #region Serialized Fields
        public Transform hatAnchor;
        public Transform shirtTransform;
        public Transform eyesAnchor;
        public Transform mouthAnchor;
        public Transform badgeAnchor;

        public SkinnedMeshRenderer rendererBody;
        public SkinnedMeshRenderer rendererArms;
        #endregion

        #region Private Fields
        private Dictionary<string, CosmeticsDataSo> _loadedCosmetics;
        private CosmeticDTO.CurrentCosmeticData _currentHatData;
        private CosmeticDTO.CurrentCosmeticData _currentShirtData;
        private CosmeticDTO.CurrentCosmeticData _currentEyesData;
        private CosmeticDTO.CurrentCosmeticData _currentMouthData;
        private CosmeticDTO.CurrentCosmeticData _currentBadgeData;

        private GameObject _currentHatInstance;
        private GameObject _currentEyesInstance;
        private GameObject _currentMouthInstance;
        private GameObject _currentBadgeInstance;

        private AsyncOperationHandle<GameObject> _currentHatHandle;
        private AsyncOperationHandle<GameObject> _currentEyesHandle;
        private AsyncOperationHandle<GameObject> _currentMouthHandle;
        private AsyncOperationHandle<GameObject> _currentBadgeHandle;

        private string _previousHatID;
        private string _previousEyesID;
        private string _previousMouthID;
        private Material _defaultShirtMaterial;
        private PlayerService _playerService;
        public string layerName_InvisibleForLocalPlayer = "InvisibleForLocalPlayer";
        #endregion

        #region Events
        public Action<CosmeticsDataSo> OnCosmeticSet;
        #endregion

        #region Networked Events
        public override void Spawned()
        {
            base.Spawned();
            if (GameServiceManager.TryGetService(out _playerService, OnServiceFound))
            {
                OnServiceFound(_playerService);
            }
        }

        private void OnServiceFound(IService service)
        {
            if (service is PlayerService playerService)
            {
                _playerService = playerService;
                InitializeCosmeticData();

                // Apply current cosmetics when spawned
                if (!string.IsNullOrEmpty(HatCosmeticID.ToString()))
                {
                    UpdateHeadCosmeticData(HatCosmeticID.ToString());
                }

                if (!string.IsNullOrEmpty(ShirtCosmeticID.ToString()))
                {
                    UpdateShirtCosmeticData(ShirtCosmeticID.ToString());
                }

                if (!string.IsNullOrEmpty(EyesCosmeticID.ToString()))
                {
                    UpdateEyesCosmeticData(EyesCosmeticID.ToString());
                }

                if (!string.IsNullOrEmpty(MouthCosmeticID.ToString()))
                {
                    UpdateMouthCosmeticData(MouthCosmeticID.ToString());
                }
                
                if (!string.IsNullOrEmpty(BadgeCosmeticID.ToString()))
                {
                    UpdateBadgeCosmeticData(BadgeCosmeticID.ToString());
                }
            }
        }

        public override void Despawned(NetworkRunner runner, bool hasState)
        {
            base.Despawned(runner, hasState);
            if (_currentHatInstance != null)
            {
                DestroyImmediate(_currentHatInstance);
                _currentHatInstance = null;
            }

            if (_currentEyesInstance != null)
            {
                DestroyImmediate(_currentEyesInstance);
                _currentEyesInstance = null;
            }

            if (_currentMouthInstance != null)
            {
                DestroyImmediate(_currentMouthInstance);
                _currentMouthInstance = null;
            }

            if (_currentHatHandle.IsValid())
            {
                Addressables.Release(_currentHatHandle);
                _currentHatHandle = default;
            }

            if (_currentEyesHandle.IsValid())
            {
                Addressables.Release(_currentEyesHandle);
                _currentEyesHandle = default;
            }

            if (_currentMouthHandle.IsValid())
            {
                Addressables.Release(_currentMouthHandle);
                _currentMouthHandle = default;
            }
        }
        #endregion

        #region Initialization
        private void InitializeCosmeticData()
        {
            _loadedCosmetics = new Dictionary<string, CosmeticsDataSo>();
            _currentHatData = new CosmeticDTO.CurrentCosmeticData();
            _currentShirtData = new CosmeticDTO.CurrentCosmeticData();
            _currentEyesData = new CosmeticDTO.CurrentCosmeticData();
            _currentMouthData = new CosmeticDTO.CurrentCosmeticData();
            _previousHatID = string.Empty;
            _previousEyesID = string.Empty;
            _previousMouthID = string.Empty;
        }
        #endregion

        #region Public Methods
        public void SetHatCosmetic(string cosmeticID)
        {
            if (!HasStateAuthority) return;
            HatCosmeticID = cosmeticID;
        }

        public void SetShirtCosmetic(string cosmeticID)
        {
            if (!HasStateAuthority) return;
            ShirtCosmeticID = cosmeticID;
        }

        public void SetEyesCosmetic(string cosmeticID)
        {
            if (!HasStateAuthority) return;
            EyesCosmeticID = cosmeticID;
        }

        public void SetMouthCosmetic(string cosmeticID)
        {
            if (!HasStateAuthority) return;
            MouthCosmeticID = cosmeticID;
        }
        
        public void SetBadgeCosmetic(string cosmeticID)
        {
            if (!HasStateAuthority) return;
            BadgeCosmeticID = cosmeticID;
        }

        public void RemoveShirtCosmetic()
        {
            if (!HasStateAuthority) return;
            ShirtCosmeticID = string.Empty;
        }

        public ref CosmeticDTO.CurrentCosmeticData GetCurrentHatData()
        {
            return ref _currentHatData;
        }

        public ref CosmeticDTO.CurrentCosmeticData GetCurrentShirtData()
        {
            return ref _currentShirtData;
        }

        public ref CosmeticDTO.CurrentCosmeticData GetCurrentEyesData()
        {
            return ref _currentEyesData;
        }

        public ref CosmeticDTO.CurrentCosmeticData GetCurrentMouthData()
        {
            return ref _currentMouthData;
        }
        #endregion

        #region Cosmetic Change Handlers
        private void OnCosmeticHatIDChanged()
        {
            UpdateHeadCosmeticData(HatCosmeticID.ToString());
        }

        private void OnCosmeticEyesIDChanged()
        {
            UpdateEyesCosmeticData(EyesCosmeticID.ToString());
        }

        private void OnCosmeticMouthIDChanged()
        {
            UpdateMouthCosmeticData(MouthCosmeticID.ToString());
        }
        
        private void OnCosmeticBadgeIDChanged()
        {
            UpdateBadgeCosmeticData(BadgeCosmeticID.ToString());
        }

        private void OnCosmeticShirtIDChanged()
        {
            UpdateShirtCosmeticData(ShirtCosmeticID.ToString());
        }
        #endregion

        #region Hat Cosmetic Methods
        private async void UpdateHeadCosmeticData(string cosmeticID)
        {
            if (string.IsNullOrEmpty(cosmeticID)) return;

            // If we haven't loaded this cosmetic yet, load it
            if (!_loadedCosmetics.ContainsKey(cosmeticID))
            {
                var handle = Addressables.LoadAssetAsync<CosmeticsDataSo>(cosmeticID);
                await handle.Task;

                if (handle.IsValid())
                {
                    _loadedCosmetics[cosmeticID] = handle.Result;
                }
                else
                {
                    Debug.LogError($"Failed to load cosmetic: {cosmeticID}");
                    return;
                }
            }

            var cosmeticData = _loadedCosmetics[cosmeticID];
            if (cosmeticData != null)
            {
                _currentHatData.SetCosmetic(cosmeticData);
                OnCosmeticSet?.Invoke(cosmeticData);
                await SpawnHat(cosmeticData);
            }
        }

        private async Task SpawnHat(CosmeticsDataSo cosmeticData)
        {
            // First, clean up the previous hat
            if (_currentHatInstance != null)
            {
                DestroyImmediate(_currentHatInstance);
                _currentHatInstance = null;
            }

            if (_currentHatHandle.IsValid())
            {
                Addressables.Release(_currentHatHandle);
                _currentHatHandle = default;
            }

            if (cosmeticData.cosmeticsPrefab == null)
            {
                Debug.LogError($"No prefab assigned to cosmetic: {cosmeticData.cosmeticsID}");
                return;
            }

            try
            {
                _currentHatHandle = Addressables.InstantiateAsync(cosmeticData.cosmeticsPrefab, hatAnchor);
                await _currentHatHandle.Task;

                if (_currentHatHandle.Status == AsyncOperationStatus.Succeeded)
                {
                    _currentHatInstance = _currentHatHandle.Result;
                    _currentHatInstance.transform.localPosition = Vector3.zero;
                    _currentHatInstance.transform.localRotation = Quaternion.identity;
                    _currentHatInstance.transform.localScale = Vector3.one;
                    if (Object.HasStateAuthority)
                    {
                        _currentHatInstance.GetComponentInChildren<CosmeticInteractable>().gameObject.layer = LayerMask.NameToLayer(layerName_InvisibleForLocalPlayer);
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to spawn hat: {e.Message}");
            }
        }
        #endregion

        #region Eyes Cosmetic Methods
        private async void UpdateEyesCosmeticData(string cosmeticID)
        {
            if (string.IsNullOrEmpty(cosmeticID)) return;

            // If we haven't loaded this cosmetic yet, load it
            if (!_loadedCosmetics.ContainsKey(cosmeticID))
            {
                var handle = Addressables.LoadAssetAsync<CosmeticsDataSo>(cosmeticID);
                await handle.Task;

                if (handle.IsValid())
                {
                    _loadedCosmetics[cosmeticID] = handle.Result;
                }
                else
                {
                    Debug.LogError($"Failed to load cosmetic: {cosmeticID}");
                    return;
                }
            }

            var cosmeticData = _loadedCosmetics[cosmeticID];
            if (cosmeticData != null)
            {
                _currentEyesData.SetCosmetic(cosmeticData);
                OnCosmeticSet?.Invoke(cosmeticData);
                await SpawnEyes(cosmeticData);
            }
        }

        private async Task SpawnEyes(CosmeticsDataSo cosmeticData)
        {
            // First, clean up the previous eyes
            if (_currentEyesInstance != null)
            {
                DestroyImmediate(_currentEyesInstance);
                _currentEyesInstance = null;
            }

            if (_currentEyesHandle.IsValid())
            {
                Addressables.Release(_currentEyesHandle);
                _currentEyesHandle = default;
            }

            if (cosmeticData.cosmeticsPrefab == null)
            {
                Debug.LogError($"No prefab assigned to cosmetic: {cosmeticData.cosmeticsID}");
                return;
            }

            try
            {
                _currentEyesHandle = Addressables.InstantiateAsync(cosmeticData.cosmeticsPrefab, eyesAnchor);
                await _currentEyesHandle.Task;

                if (_currentEyesHandle.Status == AsyncOperationStatus.Succeeded)
                {
                    _currentEyesInstance = _currentEyesHandle.Result;
                    _currentEyesInstance.transform.localPosition = Vector3.zero;
                    _currentEyesInstance.transform.localRotation = Quaternion.identity;
                    _currentEyesInstance.transform.localScale = Vector3.one;
                    if (Object.HasStateAuthority)
                    {
                        _currentEyesInstance.GetComponentInChildren<CosmeticInteractable>().gameObject.layer =
                            LayerMask.NameToLayer(layerName_InvisibleForLocalPlayer);
                    }

                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to spawn eyes: {e.Message}");
            }
        }
        #endregion

        #region Mouth Cosmetic Methods
        private async void UpdateMouthCosmeticData(string cosmeticID)
        {
            if (string.IsNullOrEmpty(cosmeticID)) return;

            // If we haven't loaded this cosmetic yet, load it
            if (!_loadedCosmetics.ContainsKey(cosmeticID))
            {
                var handle = Addressables.LoadAssetAsync<CosmeticsDataSo>(cosmeticID);
                await handle.Task;

                if (handle.IsValid())
                {
                    _loadedCosmetics[cosmeticID] = handle.Result;
                }
                else
                {
                    Debug.LogError($"Failed to load cosmetic: {cosmeticID}");
                    return;
                }
            }

            var cosmeticData = _loadedCosmetics[cosmeticID];
            if (cosmeticData != null)
            {
                _currentMouthData.SetCosmetic(cosmeticData);
                OnCosmeticSet?.Invoke(cosmeticData);
                await SpawnMouth(cosmeticData);
            }
        }

        private async Task SpawnMouth(CosmeticsDataSo cosmeticData)
        {
            // First, clean up the previous mouth
            if (_currentMouthInstance != null)
            {
                DestroyImmediate(_currentMouthInstance);
                _currentMouthInstance = null;
            }

            if (_currentMouthHandle.IsValid())
            {
                Addressables.Release(_currentMouthHandle);
                _currentMouthHandle = default;
            }

            if (cosmeticData.cosmeticsPrefab == null)
            {
                Debug.LogError($"No prefab assigned to cosmetic: {cosmeticData.cosmeticsID}");
                return;
            }

            try
            {
                _currentMouthHandle = Addressables.InstantiateAsync(cosmeticData.cosmeticsPrefab, mouthAnchor);
                await _currentMouthHandle.Task;

                if (_currentMouthHandle.Status == AsyncOperationStatus.Succeeded)
                {
                    _currentMouthInstance = _currentMouthHandle.Result;
                    _currentMouthInstance.transform.localPosition = Vector3.zero;
                    _currentMouthInstance.transform.localRotation = Quaternion.identity;
                    _currentMouthInstance.transform.localScale = Vector3.one;
                    if (Object.HasStateAuthority)
                    {
                        _currentMouthInstance.GetComponentInChildren<CosmeticInteractable>().gameObject.layer =
                            LayerMask.NameToLayer(layerName_InvisibleForLocalPlayer);
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to spawn mouth: {e.Message}");
            }
        }
        #endregion
        
        #region Badge Cosmetic Methods
        private async void UpdateBadgeCosmeticData(string cosmeticID)
        {
            if (string.IsNullOrEmpty(cosmeticID)) return;

            // If we haven't loaded this cosmetic yet, load it
            if (!_loadedCosmetics.ContainsKey(cosmeticID))
            {
                var handle = Addressables.LoadAssetAsync<CosmeticsDataSo>(cosmeticID);
                await handle.Task;

                if (handle.IsValid())
                {
                    _loadedCosmetics[cosmeticID] = handle.Result;
                }
                else
                {
                    Debug.LogError($"Failed to load cosmetic: {cosmeticID}");
                    return;
                }
            }

            var cosmeticData = _loadedCosmetics[cosmeticID];
            if (cosmeticData != null)
            {
                _currentBadgeData.SetCosmetic(cosmeticData);
                OnCosmeticSet?.Invoke(cosmeticData);
                await SpawnBadge(cosmeticData);
            }
        }

        private async Task SpawnBadge(CosmeticsDataSo cosmeticData)
        {
            // First, clean up the previous mouth
            if (_currentBadgeInstance != null)
            {
                DestroyImmediate(_currentBadgeInstance);
                _currentBadgeInstance = null;
            }

            if (_currentBadgeHandle.IsValid())
            {
                Addressables.Release(_currentBadgeHandle);
                _currentBadgeHandle = default;
            }

            if (cosmeticData.cosmeticsPrefab == null)
            {
                Debug.LogError($"No prefab assigned to cosmetic: {cosmeticData.cosmeticsID}");
                return;
            }

            try
            {
                _currentBadgeHandle = Addressables.InstantiateAsync(cosmeticData.cosmeticsPrefab, badgeAnchor);
                await _currentBadgeHandle.Task;

                if (_currentBadgeHandle.Status == AsyncOperationStatus.Succeeded)
                {
                    _currentBadgeInstance = _currentBadgeHandle.Result;
                    _currentBadgeInstance.transform.localPosition = Vector3.zero;
                    _currentBadgeInstance.transform.localRotation = Quaternion.identity;
                    _currentBadgeInstance.transform.localScale = Vector3.one;
                    if (Object.HasStateAuthority)
                    {
                        _currentBadgeInstance.GetComponentInChildren<CosmeticInteractable>().gameObject.layer =
                            LayerMask.NameToLayer(layerName_InvisibleForLocalPlayer);
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to spawn mouth: {e.Message}");
            }
        }
        #endregion
        

        #region Shirt Cosmetic Methods
        private async void UpdateShirtCosmeticData(string cosmeticID)
        {
            Debug.Log($"UpdateShirtCosmeticData called with ID: {cosmeticID}");

            if (string.IsNullOrEmpty(cosmeticID))
            {
                Debug.Log("CosmeticID is empty, returning");
                return;
            }

            // If we haven't loaded this cosmetic yet, load it
            if (!_loadedCosmetics.ContainsKey(cosmeticID))
            {
                Debug.Log($"Loading cosmetic data for ID: {cosmeticID}");
                var handle = Addressables.LoadAssetAsync<CosmeticsDataSo>(cosmeticID);
                await handle.Task;

                if (handle.IsValid())
                {
                    _loadedCosmetics[cosmeticID] = handle.Result;
                    Debug.Log($"Successfully loaded cosmetic data: {handle.Result.name}");
                }
                else
                {
                    Debug.LogError($"Failed to load cosmetic: {cosmeticID}");
                    return;
                }
            }

            var cosmeticData = _loadedCosmetics[cosmeticID];
            _currentShirtData.SetCosmetic(cosmeticData);
            if (cosmeticData != null)
            {
                Debug.Log($"Applying cosmetic data: {cosmeticData.name}");

                // Get the appropriate renderers
                SkinnedMeshRenderer bodyRenderer = null;
                SkinnedMeshRenderer armsRenderer = null;

                if (Object.HasStateAuthority)
                {
                    bodyRenderer = rendererBody;
                    armsRenderer = rendererArms;
                }
                else
                {
                    // For remote players, find the renderers on the networked object
                    var renderers = GetComponentsInChildren<SkinnedMeshRenderer>();
                    foreach (var renderer in renderers)
                    {
                        // Try to identify renderers by name
                        if (renderer.name.Contains("Body") || renderer.name.Contains("body"))
                        {
                            bodyRenderer = renderer;
                        }
                        else if (renderer.name.Contains("Arms") || renderer.name.Contains("arms"))
                        {
                            armsRenderer = renderer;
                        }
                    }

                    // If we couldn't find by name, try to find by material slot
                    if (bodyRenderer == null || armsRenderer == null)
                    {
                        foreach (var renderer in renderers)
                        {
                            if (renderer.materials.Length > 0 && bodyRenderer == null)
                            {
                                bodyRenderer = renderer;
                            }
                            else if (renderer.materials.Length > 1 && armsRenderer == null)
                            {
                                armsRenderer = renderer;
                            }
                        }
                    }
                }

                Debug.Log($"Found renderers - Body: {bodyRenderer != null}, Arms: {armsRenderer != null}");
                if (bodyRenderer != null) Debug.Log($"Body renderer name: {bodyRenderer.name}");
                if (armsRenderer != null) Debug.Log($"Arms renderer name: {armsRenderer.name}");

                if (bodyRenderer != null && armsRenderer != null)
                {
                    Debug.Log($"Body renderer materials count: {bodyRenderer.materials.Length}");
                    Debug.Log($"Arms renderer materials count: {armsRenderer.materials.Length}");

                    if (cosmeticData.cosmeticsSkinMaterial != null)
                    {
                        Debug.Log($"Applying material: {cosmeticData.cosmeticsSkinMaterial.name}");

                        // Create new material arrays to avoid modifying shared materials
                        Material[] bodyMaterials = bodyRenderer.materials;
                        Material[] armsMaterials = armsRenderer.materials;

                        if (bodyMaterials.Length > 0)
                        {
                            bodyMaterials[0] = cosmeticData.cosmeticsSkinMaterial;
                            bodyRenderer.materials = bodyMaterials;
                        }

                        if (armsMaterials.Length > 1)
                        {
                            armsMaterials[1] = cosmeticData.cosmeticsSkinMaterial;
                            armsRenderer.materials = armsMaterials;
                        }

                        Debug.Log("Materials applied successfully");
                    }
                    else
                    {
                        Debug.LogError("cosmeticsSkinMaterial is null in the cosmetic data");
                    }
                }
                else
                {
                    Debug.LogError($"Renderers not found - Body: {bodyRenderer != null}, Arms: {armsRenderer != null}");
                }
            }
            else
            {
                Debug.LogError($"Cosmetic data is null for ID: {cosmeticID}");
            }

            OnCosmeticSet?.Invoke(cosmeticData);
        }
        #endregion

    }
}