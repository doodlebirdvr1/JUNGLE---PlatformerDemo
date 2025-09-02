using Core.Systems.CosmeticSystem;
using UnityEngine;

public class CosmeticExtension
{
    private GameObject _headCosmeticPrefab;
    private CosmeticsDataSo _headCosmeticInfo;
    private const string LocalCharacterLayer = "InvisibleForLocalPlayer";

    public CosmeticExtension(ref GameObject headCosmeticPrefab)
    {
        _headCosmeticPrefab = headCosmeticPrefab;
    }

    private void OnDisable()
    {
    }

   

    public void SetCosmetic(GameObject cosmeticObject,CosmeticsDataSo cosmeticsData)
    {
       if (cosmeticsData.cosmeticType == CosmeticType.Hat)
        {
            _headCosmeticPrefab = cosmeticObject;
            _headCosmeticInfo = cosmeticsData;
        }
    }
}
