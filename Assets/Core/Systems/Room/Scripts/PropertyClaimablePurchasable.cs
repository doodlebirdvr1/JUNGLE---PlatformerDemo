using DG.Tweening;
using Fusion;
using PlayerServices;
using PlayerServices.Players;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Property
{
    public class PropertyClaimablePurchasable : PropertyPurchasable
    {
        public override float Price => 0;

        public override void Purchase(PlayerRef playerRef, PlayerControllable playerControllable)
        {
            SetOwnership(playerRef, playerControllable);
        }
    }
}