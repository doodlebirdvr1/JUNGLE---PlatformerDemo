using Fusion;
using Inventories;
using PlayerServices;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Property
{
    public class PropertiesManager : NetworkBehaviour
    {
        public List<PropertyController> controllerList = new List<PropertyController>();
        [SerializeField]
        private PlayerInventoryComponent _playerInventoryComponent;
        
        public override void Spawned()
        {
            base.Spawned();

            _playerInventoryComponent.ExecuteOrSubscribeToOnInitialize(CheckOwnership);

            for (int i = 0; i < controllerList.Count; i++)
            {
                controllerList[i].OnPropertyStateChanged += OnPropertyStateChanged;
            }
        }

        public override void Despawned(NetworkRunner runner, bool hasState)
        {
            for (int i = 0; i < controllerList.Count; i++)
            {
                controllerList[i].OnPropertyStateChanged -= OnPropertyStateChanged;
            }

            base.Despawned(runner, hasState);
        }

        private void OnPropertyStateChanged(PropertyState state)
        {
            CheckEmptyProperty();
            CheckOwnership();
        }

        public override void FixedUpdateNetwork()
        {
            base.FixedUpdateNetwork();
            CheckEmptyProperty();

        }

        private void CheckEmptyProperty()
        {
            for (int i = 0; i < controllerList.Count; i++)
            {
                if (controllerList[i].state != PropertyState.Vacant && controllerList[i].PlayerControllable == null)
                {
                    controllerList[i].ResetProperty(_playerInventoryComponent.inventory.HasItem(controllerList[i].purchasableData));
                }
            }
        }

        public bool HasProperty(PlayerRef playerRef)
        {
            for (int i = 0; i < controllerList.Count; i++)
            {
                if (controllerList[i].IsOwner(playerRef))
                {
                    return true;
                }
            }

            return false;
        }

        public void CheckOwnership()
        {
            if (HasProperty(Object.Runner.LocalPlayer))
            {
                foreach (PropertyController controller in controllerList)
                {
                    controller.DisableInteractors();
                }

                return;
            }

            foreach (PropertyController controller in controllerList)
            {
                if (controller.state == PropertyState.Owned)
                {
                    controller.DisableInteractors();
                    continue;
                }

                if (_playerInventoryComponent.inventory.HasItem(controller.purchasableData))
                {
                    controller.EnableClaim();
                }
                else
                {
                    controller.EnablePurchase();
                }
            }
        }
    }
}