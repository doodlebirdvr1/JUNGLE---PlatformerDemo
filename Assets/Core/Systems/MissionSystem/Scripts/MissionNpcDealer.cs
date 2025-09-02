using Core.Networking;
using System.Collections;
using System.Collections.Generic;
using TradeSystem;
using UnityEngine;

namespace MissionSystem
{
    public class MissionNpcDealer : DealerNpcStore
    {
        [SerializeField]
        private MissionSource _missionSource;

        protected override void ProcessInteraction(HardwareHand hand, StoreInteractor storeInteractor,
            StoreInteractable storeInteractable)
        {
            if (!_missionSource.CanProvideMission())
            {
                npcBehaviour.PlayNegativeFeedback(Runner.LocalPlayer);
                return;
            }

            base.ProcessInteraction(hand, storeInteractor, storeInteractable);
        }
    }
}
