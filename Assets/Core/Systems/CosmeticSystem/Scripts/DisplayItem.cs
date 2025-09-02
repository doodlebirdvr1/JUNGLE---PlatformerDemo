using UnityEngine;
using TMPro;
using DG.Tweening;

namespace Core.Systems.CosmeticSystem
{
    public class DisplayItem : MonoBehaviour
    {
        [Header("Display Point")]
        [SerializeField] private Transform itemDisplayPoint;
        
        [Header("UI Elements")]
        [SerializeField] private TextMeshPro itemNameText;
        [SerializeField] private TextMeshPro itemPriceText;
        [SerializeField] private TextMeshPro itemTypeText;
        [SerializeField] private TextMeshPro purchaseStateText;

        [SerializeField] private GameObject itemInfoPanel;

        public Transform DisplayPoint => itemDisplayPoint;
        public TextMeshPro NameText => itemNameText;
        public TextMeshPro PriceText => itemPriceText;
        public TextMeshPro PurcaseStateText => purchaseStateText;
        public TextMeshPro TypeText => itemTypeText;

        public GameObject InfoPanel => itemInfoPanel;

        public void Show()
        {
            gameObject.SetActive(true);
            transform.localScale = Vector3.zero;
            transform.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBack);
        }

        public void Hide()
        {
            transform.DOScale(Vector3.zero, 0.3f)
             .SetEase(Ease.InBack)
             .OnComplete(() => gameObject.SetActive(false));
        }

        private void OnValidate()
        {
            // Auto-find display point if not set
            if (itemDisplayPoint == null)
            {
                itemDisplayPoint = transform;
            }
        }
    }
} 