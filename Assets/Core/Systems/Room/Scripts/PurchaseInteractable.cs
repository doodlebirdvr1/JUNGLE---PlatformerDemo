using DG.Tweening;
using PlayerServices.Players;
using PlayerServices;
using TMPro;
using UnityEngine;
using Interactions;
using Oculus.Platform.Models;

namespace Property
{
    public class PurchaseInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField]
        private MonoBehaviour _purchasableComponent;
        private IPurchasable _purchasable => _purchasableComponent as IPurchasable;
        [SerializeField]
        private Renderer _renderer;
        [SerializeField]
        private Material _enoughMoneyMaterial;
        [SerializeField]
        private Material _notEnoughMoneyMaterial;
        [SerializeField]
        private TMP_Text _priceText;
        [SerializeField]
        protected AudioClip positiveSound;
        [SerializeField]
        protected AudioClip negativeSound;


        private PlayerService _playerservice;
        private PlayerControllable _playerControllable;
        private PlayerEconomy _playerEconomy;

        private float _interactionDelay = .5f;
        private float _nextInteractionTime;

        private bool _isPurchased;

        private bool _isDeactivating;
        private void Start()
        {
            UpdatePriceText(_purchasable.Price);
            if (GameServiceManager.TryGetService(out _playerservice, OnServiceFound))
            {
                OnServiceFound(_playerservice);
            }
        }

        private void UpdatePriceText(float price)
        {
            _priceText.text = price == 0 ? "Free" : $"{price}$";

        }
        private void PriceChanged(float price)
        {
            UpdatePriceText(price);
            if (_playerEconomy != null)
            {
                MoneyChanged(_playerEconomy.Money);
            }
        }
        private void OnEnable()
        {
            _purchasable.OnPriceChange += PriceChanged;
        }
        private void OnDisable()
        {

            if (_playerEconomy != null)
            {
                _playerEconomy.OnMoneyChanged -= MoneyChanged;

            }
            _purchasable.OnPriceChange -= PriceChanged;

        }

        public void Interact(GameObject obj)
        {
            if (_isPurchased || _nextInteractionTime > Time.time) return;

            _nextInteractionTime = Time.time + _interactionDelay;
            if (_playerEconomy == null)
            {
                Debug.LogWarning("Player economy service not found.");

                return;
            }


            if (_playerEconomy.Money < _purchasable.Price)
            {
                Debug.Log("Not Enough money");
                SFXPlayer.Instance.Play3D(negativeSound, transform.position);
                DG.Tweening.Sequence purchaseSequence = DOTween.Sequence();

                purchaseSequence
                    .Append(transform.DOScale(1.2f, 0.1f).SetEase(Ease.OutBounce))
                    .Append(transform.DOScale(1f, 0.05f).SetEase(Ease.InBounce));

                return;
            }

            _playerEconomy.OnMoneyChanged -= MoneyChanged;
            _playerEconomy.DeductMoney(_purchasable.Price);
            _purchasable.Purchase(_playerControllable.Object.StateAuthority, _playerControllable);
            Purchased();
            SFXPlayer.Instance.Play3D(positiveSound, transform.position);
        }
        private void Purchased()
        {
            if (_isPurchased) return;
            _isPurchased = true;
            OnPurchased();

        }

        private void OnPurchased()
        {
            if (!_isPurchased) return;
            Deactivate();
        }
        public bool IsValid()
        {
            return _purchasable.IsPurchasable();
        }


        private void MoneyChanged(float money)
        {
            if (_purchasable == null || _renderer == null || _isPurchased)
                return;

            _renderer.material = money >= _purchasable.Price
                ? _enoughMoneyMaterial
                : _notEnoughMoneyMaterial;
        }

        private void OnServiceFound(IService service)
        {
            _playerservice = service as PlayerService;
            if (_playerservice.TryGetLocalPlayerControllable(out _playerControllable))
            {
                SetPlayerEconomy();

            }
            else
            {
                _playerservice.OnRegistered += OnPlayerControllableReg;
            }

        }

        private void OnPlayerControllableReg(PlayerControllable playerControllable)
        {
            if (playerControllable.IsLocalNetworkRig)
            {
                _playerControllable = playerControllable;
                _playerservice.OnRegistered -= OnPlayerControllableReg;
                SetPlayerEconomy();
            }
        }
        private void SetPlayerEconomy()
        {
            _playerEconomy = _playerControllable.playerEconomy;

            _playerEconomy.OnMoneyChanged += MoneyChanged;

            MoneyChanged(_playerEconomy.Money);

            if (_isPurchased) gameObject.SetActive(false);

        }

        public void Activate()
        {
            _isPurchased = false;
            _nextInteractionTime = 0;
            transform.localScale = Vector3.one;
            gameObject.SetActive(true);

            if (_playerControllable != null)
            {
                _playerControllable.playerEconomy.OnMoneyChanged += MoneyChanged;
                MoneyChanged(_playerEconomy.Money);
            }
        }
        public void Deactivate()
        {
            if (_isDeactivating || !gameObject.activeSelf) return;
            _isDeactivating = true;
            DG.Tweening.Sequence purchaseSequence = DOTween.Sequence();

            purchaseSequence
                .Append(transform.DOScale(1.2f, 0.1f).SetEase(Ease.OutBounce))
                .Append(transform.DOScale(0.2f, 0.1f).SetEase(Ease.InOutSine))
                .OnComplete(() =>
                {
                    gameObject.SetActive(false);
                    _isDeactivating = false;
                });
        }
    }
}