using Interactions;
using PlayerServices.Players;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace WantedSystem
{
    public class WantedGrabHandler : MonoBehaviour
    {
        [SerializeField]
        private PlayerControllable _playerControllable;
        [SerializeField]
        private Grabber _grabber;
        [SerializeField]
        private ItemLookupTable _itemLookupTable;
        private ItemLookupData _wantedItemData;
        private void Start()
        {
            _grabber.OnGrabbed += OnGrabbed;
            _grabber.OnReleased += OnRelease;

        }

        private void OnDestroy()
        {
            _grabber.OnGrabbed -= OnGrabbed;
            _grabber.OnReleased -= OnRelease;
        }

        public void OnGrabbed(IGrabbable grabbable)
        {
            if (grabbable is IItem wantedItem && _itemLookupTable.TryGetValueDataById(wantedItem.ItemID, out _wantedItemData))
            {
                _playerControllable.UpdateWantedValue(_wantedItemData.wantedValue);
            }
        }

        public void OnRelease(IGrabbable grabbable)
        {
            if (grabbable is IItem wantedItem && _itemLookupTable.TryGetValueDataById(wantedItem.ItemID, out _wantedItemData))
            {
                _playerControllable.UpdateWantedValue(-_wantedItemData.wantedValue);
            }
        }
    }
}