using DG.Tweening;
using PlayerServices.Players;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using TMPro;
using UnityEngine;

public class CarSellerNpcBehaviour : DealerNPCBehaviour
{
    [SerializeField]
    private CarSellerGarage _carSellerGarage;
    [SerializeField] private BaseCarNpcStore _carSellerNpcStore;

    protected override void OnClosePlayerAdded(PlayerController player)
    {
        if (!_carSellerGarage.IsDoorOpen && _carSellerNpcStore.CheckStock())
        {
            base.OnClosePlayerAdded(player);
        }
    }
}
