using System;
using Core.Systems.CosmeticSystem;
using UnityEngine;


namespace Cosmetic
{
    public class CosmeticDTO : MonoBehaviour
    {
        [Serializable]
        public struct CurrentCosmeticData
        {
            private CosmeticsDataSo _currentCosmetic;

            public Action OnCosmeticChanged;
            public void SetCosmetic(CosmeticsDataSo cosmeticsData)
            {
                _currentCosmetic = cosmeticsData;
                OnCosmeticChanged?.Invoke();

            }

            public readonly string GetCosmeticID()
            {
                if (_currentCosmetic == null)
                {
                    return null;
                }
                else
                {
                    return _currentCosmetic.cosmeticsID;
                }
            }

            public CosmeticsDataSo GetCosmeticData()
            {
                return _currentCosmetic;
            }
        }
    }
}


