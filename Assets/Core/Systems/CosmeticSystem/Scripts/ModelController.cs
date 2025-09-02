using ExitGames.Client.Photon.StructWrapping;
using PlayerServices;
using PlayerServices.Players;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.Serialization;

namespace Core.Systems.CosmeticSystem
{
    public class ModelController : MonoBehaviour
    {
        #region Serialized Fields
        [SerializeField] private NetworkedCosmeticData _networkedCosmeticData;
        [SerializeField] private Transform _hatAnchor;
        [SerializeField] private Transform _mouthAnchor;
        [SerializeField] private Transform _badgeAnchor;
        [SerializeField] private Transform _eyesAnchor;

        [SerializeField] private Transform _shirtTransform;
        [SerializeField] private Transform _armsTransform;
        #endregion

        #region Private Fields
        private GameObject _currentHatInstance;
        private GameObject _currentMouthInstance;
        private GameObject _currentBadgeInstance;
        private GameObject _currentEyesInstance;


        private GameObject _currentShirtInstance;
        private AsyncOperationHandle<GameObject> _currentHatHandle;
        private AsyncOperationHandle<GameObject> _currentMouthHandle;
        private AsyncOperationHandle<GameObject> _currentBadgeHandle;
        private AsyncOperationHandle<GameObject> _currentEyesHandle;


        private AsyncOperationHandle<GameObject> _currentShirtHandle;
        private PlayerService _playerService;
        private Material _defaultShirtMaterial;
        private Material _defaultArmsMaterial;
        private SkinnedMeshRenderer _shirtRenderer;
        private SkinnedMeshRenderer _armsRenderer;
        #endregion

        #region Unity Lifecycle
        void Start()
        {
            if (GameServiceManager.TryGetService(out _playerService, OnServiceFound))
            {
                OnServiceFound(_playerService);
            }

            // Initialize renderers
            if (_shirtTransform != null)
            {
                _shirtRenderer = _shirtTransform.GetComponent<SkinnedMeshRenderer>();
                if (_shirtRenderer != null && _shirtRenderer.materials.Length > 0)
                {
                    _defaultShirtMaterial = _shirtRenderer.materials[0];
                }
            }

            if (_armsTransform != null)
            {
                _armsRenderer = _armsTransform.GetComponent<SkinnedMeshRenderer>();
                if (_armsRenderer != null && _armsRenderer.materials.Length > 1)
                {
                    _defaultArmsMaterial = _armsRenderer.materials[1];
                }
            }
        }

        private void OnDestroy()
        {
            if (_playerService != null)
            {
                _playerService.OnUnregistered -= Initialize;
            }
            
            if (_networkedCosmeticData != null)
            {
                _networkedCosmeticData.OnCosmeticSet -= OnCosmeticChanged;
            }
        
            CleanupAllCosmetics();
        }
        #endregion

        #region Service Methods
        void OnServiceFound(IService service)
        {
            if (service is PlayerService playerService)
            {
                _playerService = playerService;
                _playerService.OnRegistered += Initialize;
            }
        }

        void Initialize(PlayerControllable playerControllable)
        {
            if (_networkedCosmeticData == null)
            {
                _networkedCosmeticData = playerControllable.networkCosmeticData;
                _networkedCosmeticData.OnCosmeticSet += OnCosmeticChanged;

                // Apply current cosmetics if they exist
                var currentHatData = _networkedCosmeticData.GetCurrentHatData();
                var currentShirtData = _networkedCosmeticData.GetCurrentShirtData();

                if (currentHatData.GetCosmeticData() != null)
                {
                    UpdateHatCosmetic(currentHatData.GetCosmeticData());
                }

                if (currentShirtData.GetCosmeticData() != null)
                {
                    UpdateShirtCosmetic(currentShirtData.GetCosmeticData());
                }
            }
        }
        #endregion

        #region Cosmetic Methods
        private void OnCosmeticChanged(CosmeticsDataSo cosmeticsDataSo)
        {
            if (cosmeticsDataSo == null) return;

            Debug.Log($"Cosmetic changed: {cosmeticsDataSo.name} of type {cosmeticsDataSo.cosmeticType}");

            switch (cosmeticsDataSo.cosmeticType)
            {
                case CosmeticType.Hat:
                    UpdateHatCosmetic(cosmeticsDataSo);
                    break;
                case CosmeticType.Mouth:
                    UpdateMouthCosmetic(cosmeticsDataSo);
                    break;
                case CosmeticType.Badge:
                    UpdateBadgeCosmetic(cosmeticsDataSo);
                    break;
                case CosmeticType.Shirt:
                    UpdateShirtCosmetic(cosmeticsDataSo);
                    break;
                case CosmeticType.Eyes:
                    UpdateEyesCosmetic(cosmeticsDataSo);
                    break;
                default:
                    Debug.LogWarning($"Unsupported cosmetic type: {cosmeticsDataSo.cosmeticType}");
                    break;
            }
        }
        
        private async void UpdateEyesCosmetic(CosmeticsDataSo cosmeticData)
        {
            if (cosmeticData.cosmeticsPrefab == null)
            {
                Debug.LogError("No prefab assigned to hat cosmetic");
                return;
            }

            // Clean up previous eyes
            CleanupEyesCosmetic();

            try
            {
                // Load and instantiate the new hat
                _currentEyesHandle = Addressables.InstantiateAsync(cosmeticData.cosmeticsPrefab, _eyesAnchor);
                await _currentEyesHandle.Task;

                if (_currentEyesHandle.Status == AsyncOperationStatus.Succeeded)
                {
                    _currentEyesInstance = _currentEyesHandle.Result;
                
                    // Set the transform
                    _currentEyesInstance.transform.localPosition = Vector3.zero;
                    _currentEyesInstance.transform.localRotation = Quaternion.identity;
                    _currentEyesInstance.transform.localScale = Vector3.one;
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Failed to spawn hat cosmetic: {e.Message}");
            }
        }

        private async void UpdateHatCosmetic(CosmeticsDataSo cosmeticData)
        {
            if (cosmeticData.cosmeticsPrefab == null)
            {
                Debug.LogError("No prefab assigned to hat cosmetic");
                return;
            }

            // Clean up previous hat
            CleanupHatCosmetic();

            try
            {
                // Load and instantiate the new hat
                _currentHatHandle = Addressables.InstantiateAsync(cosmeticData.cosmeticsPrefab, _hatAnchor);
                await _currentHatHandle.Task;

                if (_currentHatHandle.Status == AsyncOperationStatus.Succeeded)
                {
                    _currentHatInstance = _currentHatHandle.Result;
                
                    // Set the transform
                    _currentHatInstance.transform.localPosition = Vector3.zero;
                    _currentHatInstance.transform.localRotation = Quaternion.identity;
                    _currentHatInstance.transform.localScale = Vector3.one;
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Failed to spawn hat cosmetic: {e.Message}");
            }
        }
        
        private async void UpdateBadgeCosmetic(CosmeticsDataSo cosmeticData)
        {
            if (cosmeticData.cosmeticsPrefab == null)
            {
                Debug.LogError("No prefab assigned to hat cosmetic");
                return;
            }

            // Clean up previous hat
            CleanupBadgeCosmetic();

            try
            {
                // Load and instantiate the new hat
                _currentBadgeHandle = Addressables.InstantiateAsync(cosmeticData.cosmeticsPrefab, _badgeAnchor);
                await _currentBadgeHandle.Task;

                if (_currentBadgeHandle.Status == AsyncOperationStatus.Succeeded)
                {
                    _currentBadgeInstance = _currentBadgeHandle.Result;
                
                    // Set the transform
                    _currentBadgeInstance.transform.localPosition = Vector3.zero;
                    _currentBadgeInstance.transform.localRotation = Quaternion.identity;
                    _currentBadgeInstance.transform.localScale = Vector3.one;
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Failed to spawn hat cosmetic: {e.Message}");
            }
        }
        
        private async void UpdateMouthCosmetic(CosmeticsDataSo cosmeticData)
        {
            if (cosmeticData.cosmeticsPrefab == null)
            {
                Debug.LogError("No prefab assigned to hat cosmetic");
                return;
            }

            // Clean up previous hat
            CleanupMouthCosmetic();

            try
            {
                // Load and instantiate the new hat
                _currentMouthHandle = Addressables.InstantiateAsync(cosmeticData.cosmeticsPrefab, _mouthAnchor);
                await _currentMouthHandle.Task;

                if (_currentMouthHandle.Status == AsyncOperationStatus.Succeeded)
                {
                    _currentMouthInstance = _currentMouthHandle.Result;
                
                    // Set the transform
                    _currentMouthInstance.transform.localPosition = Vector3.zero;
                    _currentMouthInstance.transform.localRotation = Quaternion.identity;
                    _currentMouthInstance.transform.localScale = Vector3.one;
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Failed to spawn hat cosmetic: {e.Message}");
            }
        }

        private void UpdateShirtCosmetic(CosmeticsDataSo cosmeticData)
        {
            if (cosmeticData.cosmeticsSkinMaterial == null)
            {
                Debug.LogError("No material assigned to shirt cosmetic");
                return;
            }

            try
            {
                // Update shirt material
                if (_shirtRenderer != null)
                {
                    var materials = _shirtRenderer.materials;
                    if (materials.Length > 0)
                    {
                        materials[0] = cosmeticData.cosmeticsSkinMaterial;
                        _shirtRenderer.materials = materials;
                    }
                }

                // Update arms material
                if (_armsRenderer != null)
                {
                    var materials = _armsRenderer.materials;
                    if (materials.Length > 1)
                    {
                        materials[1] = cosmeticData.cosmeticsSkinMaterial;
                        _armsRenderer.materials = materials;
                    }
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Failed to update shirt cosmetic: {e.Message}");
            }
        }

        private void CleanupAllCosmetics()
        {
            CleanupHatCosmetic();
            CleanupShirtCosmetic();
        }

        private void CleanupHatCosmetic()
        {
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
        }
        
        private void CleanupEyesCosmetic()
        {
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
        }
        
        private void CleanupBadgeCosmetic()
        {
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
        }
        
        private void CleanupMouthCosmetic()
        {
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
        }


        private void CleanupShirtCosmetic()
        {
            // Restore default shirt material
            if (_shirtRenderer != null && _defaultShirtMaterial != null)
            {
                var materials = _shirtRenderer.materials;
                if (materials.Length > 0)
                {
                    materials[0] = _defaultShirtMaterial;
                    _shirtRenderer.materials = materials;
                }
            }

            // Restore default arms material
            if (_armsRenderer != null && _defaultArmsMaterial != null)
            {
                var materials = _armsRenderer.materials;
                if (materials.Length > 1)
                {
                    materials[1] = _defaultArmsMaterial;
                    _armsRenderer.materials = materials;
                }
            }
        }
        #endregion
    }
}