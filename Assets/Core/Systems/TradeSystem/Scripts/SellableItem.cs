using Interactions;
using UnityEngine;
using WantedSystem;
namespace TradeSystem
{
    public class SellableItem : Item, ISellable, IItem
    {

        [Header("Sellable")]
        [SerializeField]
        private TradableData _tradableData;
        public TradableData tradableData => _tradableData;
    }
}