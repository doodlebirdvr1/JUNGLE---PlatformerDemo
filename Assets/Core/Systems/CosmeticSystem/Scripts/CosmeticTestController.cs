using UnityEngine;
using Fusion;
using NaughtyAttributes;
using System.Collections.Generic;
using UnityEngine.AddressableAssets;
using System.Threading.Tasks;
using System.Linq;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Core.Systems.CosmeticSystem
{
    public class CosmeticTestController : MonoBehaviour
    {
        #region Serialized Fields
        [SerializeField] private NetworkedCosmeticData _cosmeticData;
        #endregion

        #region Private Fields
        private int _currentHatIndex = 0;
        private int _currentShirtIndex = 0;
        private int _currentEyesIndex = 0;
        private int _currentMouthIndex = 0;
        private int _currentBadgeIndex = 0;

        private List<CosmeticsDataSo> _hatCosmetics = new List<CosmeticsDataSo>();
        private List<CosmeticsDataSo> _shirtCosmetics = new List<CosmeticsDataSo>();
        private List<CosmeticsDataSo> _eyesCosmetics = new List<CosmeticsDataSo>();
        private List<CosmeticsDataSo> _mouthCosmetics = new List<CosmeticsDataSo>();
        private List<CosmeticsDataSo> _badgeCosmetics = new List<CosmeticsDataSo>();

        #endregion

        #region Unity Lifecycle
        private async void Start()
        {
            if (_cosmeticData == null)
            {
                _cosmeticData = GetComponent<NetworkedCosmeticData>();
            }

            await LoadAllCosmetics();
        }
        #endregion

        #region Cosmetic Loading
        private async Task LoadAllCosmetics()
        {
            try
            {
                Debug.Log("Starting to load cosmetics with label 'Cosmetic'");
                var handle = Addressables.LoadAssetsAsync<CosmeticsDataSo>("Cosmetic", (cosmetic) =>
                {
                    if (cosmetic != null)
                    {
                        switch (cosmetic.cosmeticType)
                        {
                            case CosmeticType.Hat:
                                _hatCosmetics.Add(cosmetic);
                                break;
                            case CosmeticType.Shirt:
                                _shirtCosmetics.Add(cosmetic);
                                break;
                            case CosmeticType.Eyes:
                                _eyesCosmetics.Add(cosmetic);
                                break;
                            case CosmeticType.Mouth:
                                _mouthCosmetics.Add(cosmetic);
                                break;
                            case CosmeticType.Badge:
                                _badgeCosmetics.Add(cosmetic);
                                break;
                        }
                    }
                });

                await handle.Task;

                if (handle.Status == AsyncOperationStatus.Succeeded)
                {
                    Debug.Log($"Successfully loaded cosmetics. Found: {_hatCosmetics.Count} hats, {_shirtCosmetics.Count} shirts, {_eyesCosmetics.Count} eyes, {_mouthCosmetics.Count} mouths");
                }
                else
                {
                    Debug.LogError($"Failed to load cosmetics. Status: {handle.Status}");
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Error loading cosmetics: {e.Message}\n{e.StackTrace}");
            }
        }
        #endregion

        #region Hat Test Methods
        [Button("Next Hat")]
        private void TestNextHat()
        {
            if (_hatCosmetics.Count > 0)
            {
                _currentHatIndex = (_currentHatIndex + 1) % _hatCosmetics.Count;
                TestHatCosmetic();
            }
        }

        [Button("Previous Hat")]
        private void TestPreviousHat()
        {
            if (_hatCosmetics.Count > 0)
            {
                _currentHatIndex = (_currentHatIndex - 1 + _hatCosmetics.Count) % _hatCosmetics.Count;
                TestHatCosmetic();
            }
        }
        #endregion

        #region Shirt Test Methods
        [Button("Next Shirt")]
        private void TestNextShirt()
        {
            if (_shirtCosmetics.Count > 0)
            {
                _currentShirtIndex = (_currentShirtIndex + 1) % _shirtCosmetics.Count;
                TestShirtCosmetic();
            }
        }

        [Button("Previous Shirt")]
        private void TestPreviousShirt()
        {
            if (_shirtCosmetics.Count > 0)
            {
                _currentShirtIndex = (_currentShirtIndex - 1 + _shirtCosmetics.Count) % _shirtCosmetics.Count;
                TestShirtCosmetic();
            }
        }
        #endregion

        #region Eyes Test Methods
        [Button("Next Eyes")]
        private void TestNextEyes()
        {
            if (_eyesCosmetics.Count > 0)
            {
                _currentEyesIndex = (_currentEyesIndex + 1) % _eyesCosmetics.Count;
                TestEyesCosmetic();
            }
        }

        [Button("Previous Eyes")]
        private void TestPreviousEyes()
        {
            if (_eyesCosmetics.Count > 0)
            {
                _currentEyesIndex = (_currentEyesIndex - 1 + _eyesCosmetics.Count) % _eyesCosmetics.Count;
                TestEyesCosmetic();
            }
        }
        #endregion

        #region Mouth Test Methods
        [Button("Next Mouth")]
        private void TestNextMouth()
        {
            if (_mouthCosmetics.Count > 0)
            {
                _currentMouthIndex = (_currentMouthIndex + 1) % _mouthCosmetics.Count;
                TestMouthCosmetic();
            }
        }

        [Button("Previous Mouth")]
        private void TestPreviousMouth()
        {
            if (_mouthCosmetics.Count > 0)
            {
                _currentMouthIndex = (_currentMouthIndex - 1 + _mouthCosmetics.Count) % _mouthCosmetics.Count;
                TestMouthCosmetic();
            }
        }
        #endregion
        
        #region Badge Test Methods
        [Button("Next Badge")]
        private void TestNextBadge()
        {
            if (_badgeCosmetics.Count > 0)
            {
                _currentBadgeIndex = (_currentBadgeIndex + 1) % _badgeCosmetics.Count;
                TestBadgeCosmetic();
            }
        }

        [Button("Previous Badge")]
        private void TestPreviousBadge()
        {
            if (_badgeCosmetics.Count > 0)
            {
                _currentBadgeIndex = (_currentBadgeIndex - 1 + _badgeCosmetics.Count) % _badgeCosmetics.Count;
                TestBadgeCosmetic();
            }
        }
        #endregion

        #region Private Methods
        private void TestHatCosmetic()
        {
            if (_cosmeticData != null && _currentHatIndex < _hatCosmetics.Count)
            {
                var cosmetic = _hatCosmetics[_currentHatIndex];
                Debug.Log($"Testing hat cosmetic: {cosmetic.cosmeticsID}");
                _cosmeticData.SetHatCosmetic(cosmetic.cosmeticsID);
            }
        }
        
        private void TestShirtCosmetic()
        {
            if (_cosmeticData != null && _currentShirtIndex < _shirtCosmetics.Count)
            {
                var cosmetic = _shirtCosmetics[_currentShirtIndex];
                Debug.Log($"Testing shirt cosmetic: {cosmetic.cosmeticsID}");
                _cosmeticData.SetShirtCosmetic(cosmetic.cosmeticsID);
            }
        }

        private void TestEyesCosmetic()
        {
            if (_cosmeticData != null && _currentEyesIndex < _eyesCosmetics.Count)
            {
                var cosmetic = _eyesCosmetics[_currentEyesIndex];
                Debug.Log($"Testing eyes cosmetic: {cosmetic.cosmeticsID}");
                _cosmeticData.SetEyesCosmetic(cosmetic.cosmeticsID);
            }
        }

        private void TestMouthCosmetic()
        {
            if (_cosmeticData != null && _currentMouthIndex < _mouthCosmetics.Count)
            {
                var cosmetic = _mouthCosmetics[_currentMouthIndex];
                Debug.Log($"Testing mouth cosmetic: {cosmetic.cosmeticsID}");
                _cosmeticData.SetMouthCosmetic(cosmetic.cosmeticsID);
            }
        }
        
        private void TestBadgeCosmetic()
        {
            if (_cosmeticData != null && _currentBadgeIndex < _badgeCosmetics.Count)
            {
                var cosmetic = _badgeCosmetics[_currentBadgeIndex];
                Debug.Log($"Testing badge cosmetic: {cosmetic.cosmeticsID}");
                _cosmeticData.SetBadgeCosmetic(cosmetic.cosmeticsID);
            }
        }
        #endregion

        #region Debug Info
        [Button("Print Loaded Cosmetics")]
        private void PrintLoadedCosmetics()
        {
            Debug.Log($"Hats: {_hatCosmetics.Count}");
            foreach (var hat in _hatCosmetics)
            {
                Debug.Log($"- {hat.cosmeticsID}");
            }

            Debug.Log($"Shirts: {_shirtCosmetics.Count}");
            foreach (var shirt in _shirtCosmetics)
            {
                Debug.Log($"- {shirt.cosmeticsID}");
            }

            Debug.Log($"Eyes: {_eyesCosmetics.Count}");
            foreach (var eyes in _eyesCosmetics)
            {
                Debug.Log($"- {eyes.cosmeticsID}");
            }

            Debug.Log($"Mouths: {_mouthCosmetics.Count}");
            foreach (var mouth in _mouthCosmetics)
            {
                Debug.Log($"- {mouth.cosmeticsID}");
            }
        }
        #endregion
    }
} 