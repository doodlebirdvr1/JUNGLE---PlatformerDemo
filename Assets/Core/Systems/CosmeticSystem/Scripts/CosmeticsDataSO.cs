using System;
using Inventories;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Serialization;

namespace Core.Systems.CosmeticSystem
{
    public enum CosmeticType { Hat, Mouth, Body, Shirt, Eyes, Belt, Badge, }

    [CreateAssetMenu(fileName = "CosmeticScriptableObject", menuName = "GTAVR/ScriptableObject/CosmeticsInfo")]
    public class CosmeticsDataSo : ScriptableObject, IInventoryItem
    {
        [field: SerializeField]
        public string id { get; private set; }
        [field: SerializeField]
        public string stackId { get; private set; } = "default";

        [Header("Cosmetic Data")]
        public string cosmeticsID;
        public string cosmeticsName;
        public int cosmeticsPrice;
        public CosmeticType cosmeticType;

        [Header("Cosmetic Components")]
        public Sprite cosmeticsSprite;
        public AssetReference cosmeticsPrefab;
        public GameObject othercosmeticsObject;

        [Header("Skin(eye material will be used with skin cosmetics)")]
        public Material cosmeticsSkinMaterial;
        public Material eyeSkinMaterial;

        [Header("Cosmetic Options")]
        public bool isVisible = false;
        [InfoBox(" Normal Cosmetics = true \n Game Mechanic Assests = false")]
        public bool canSavePlayerPref = true;

        [Serializable]
        public struct TransformData
        {
            public Vector3 position;
            public Vector3 rotation;
            public Vector3 scale;
        }
    }
}


