using Oculus.Platform.Models;
using Oculus.Platform;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System;

namespace Core.Systems.OculusServices
{

    /// <summary>
    /// allow communication with Oculus store
    /// </summary>
    public class OculusIAP
    {
        public bool isInitialized { get; private set; } = false;
        private Dictionary<string, Purchase> _ownedProducts = new Dictionary<string, Purchase>();
        public IReadOnlyCollection<string> ownedProducts => _ownedProducts.Keys;

        public delegate void IntilizationHandler();
        public event IntilizationHandler OnInitalize;

        public delegate void PurchaseResultHandler(string productSku);
        public event PurchaseResultHandler OnPurchaseSuccess;

        /// <summary>
        /// Get All user owned Item before allowing any purchases
        /// </summary>
        public void Initialize()
        {
            IAP.GetViewerPurchases().OnComplete((Message<PurchaseList> msg) =>
            {
                if (msg.IsError)
                {
                    Debug.LogError($"[{nameof(OculusIAP)}] Failed to get purchase list.");
                    return;
                }

                foreach (Purchase purchase in msg.Data)
                {
                    _ownedProducts.Add(purchase.Sku, purchase);
                }

                isInitialized = true;
                Debug.Log($"[{nameof(OculusIAP)}] initialized properly.");

            });
        }

        /// <summary>
        /// Will immediately trigger a callback if the inventory is already initialize, otherwise it will register to the <see cref="OnInitalize"/> event
        /// </summary>
        /// <param name="callback">Your callback when inventory is ready</param>
        public void ExecuteOrSubscribeToOnInitialize(IntilizationHandler callback = null)
        {
            if (isInitialized)
            {
                callback?.Invoke();
            }

            if (callback != null)
            {
                OnInitalize += callback;
            }
        }

        /// <summary>
        /// Check if the item is owned by a player
        /// </summary>
        /// <param name="productSku">item id</param>
        /// <param name="product">more information about the purchase</param>
        /// <returns></returns>
        public bool hasProduct(string productSku)
        {
            return _ownedProducts.ContainsKey(productSku);
        }

        /// <summary>
        /// Get Additional information about a product
        /// </summary>
        public void GetProduct(string productSku, Action<Product> onSuccess = null, Action<string> onFailure = null)
        {
            if (!isInitialized)
            {
                Debug.LogWarning("User is not entitled. Cannot make purchases.");
                return;
            }

            Debug.Log($" [{nameof(OculusIAP)}] requested product info of id: {productSku} ");
            try
            {
                IAP.GetProductsBySKU(new string[] { productSku }).OnComplete((Message<ProductList> msg) =>
                {
                    if (msg.IsError || msg.Data.Count == 0)
                    {
                        Debug.LogError("Could not fetch product info.");
                        onFailure?.Invoke(productSku);
                        return;
                    }

                    Product product = msg.Data[0];
                    onSuccess?.Invoke(product);
                });
            }
            catch (Exception e)
            {
                Debug.LogError($"[{nameof(OculusIAP)}] exception with message: {e.Message}");
            }
        }

        /// <summary>
        /// Buy product through oculus
        /// </summary>
        /// <param name="productSku">the product id</param>
        /// <param name="onSuccess">called if purchase was successful</param>
        /// <param name="onFailure">called if purchase failed</param>
        public void BuyProduct(string productSku, Action<Purchase> onSuccess = null, Action<string> onFailure = null)
        {
            if (!isInitialized)
            {
                Debug.LogError("Store was not initialized");
                return;
            }
            Debug.Log($" [{nameof(OculusIAP)}] requested purchase of product with id: {productSku} ");

            IAP.LaunchCheckoutFlow(productSku).OnComplete((Message<Purchase> msg) =>
            {
                if (msg.IsError)
                {
                    Debug.LogError("Purchase failed or canceled.");
                    onFailure?.Invoke(productSku);
                    return;
                }

                Debug.Log($"[{nameof(OculusIAP)}] Purchase successful:{msg.Data.Sku}");
                _ownedProducts.Add(msg.Data.Sku, msg.Data);
                OnPurchaseSuccess?.Invoke(msg.Data.Sku);
                onSuccess?.Invoke(msg.Data);
            });

        }
    }
}