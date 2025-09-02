using Interactions;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using WantedSystem;

namespace TradeSystem
{
    public class Item : NetworkGrabbable, IItem
    {
        [Header("Item")]
        [SerializeField]
        private string _itemID;
        public string ItemID => _itemID;
    }
}