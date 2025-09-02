using DeliverySystem;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace DeliverySystem
{
    public class DeliveryEffectHandler : MonoBehaviour
    {
        [SerializeField]
        private List<GameObject> _visuals;
        [SerializeField]
        private Deliverable _deliverable;
        [SerializeField]
        private DeliveryData _deliveryData;
        [SerializeField]
        private Effect _missionStartEffect;
        [SerializeField]
        private Effect _missionTimeEffect;
        [SerializeField]
        private Effect _rewardEffect;
        [SerializeField]
        private Effect _destructionEffect;


        private void Start()
        {
            _deliveryData.OnDeliveryStateChangedRender += DeliveryState_OnDeliveryStateChangedRender;
            _deliverable.OnInitialized += Deliverable_Initialize;
        }

        private void OnDestroy()
        {
            _deliveryData.OnDeliveryStateChangedRender -= DeliveryState_OnDeliveryStateChangedRender;
            _deliverable.OnInitialized -= Deliverable_Initialize;
        }

        private void Deliverable_Initialize(IDeliverable deliveryable)
        {
            if (_deliveryData.isValid && _deliveryData.Object.HasStateAuthority)
            {
                _missionStartEffect.Initialize();
                _missionTimeEffect.Initialize();
            }
        }

        private void DeliveryState_OnDeliveryStateChangedRender(DeliveryState state)
        {
            switch (state)
            {

                case DeliveryState.Delivered:
                    {
                        if (_deliveryData.isValid && _deliveryData.Object.HasStateAuthority)
                        {
                            _rewardEffect.Initialize();
                        }

                        foreach (GameObject _visual in _visuals)
                        {
                            _visual.SetActive(false);
                        }
                        break;
                    }

                case DeliveryState.Expired:
                    {
                        if (_deliveryData.isValid && _deliveryData.Object.HasStateAuthority)
                        {
                            _destructionEffect.Initialize();
                        }

                        foreach (GameObject _visual in _visuals)
                        {
                            _visual.SetActive(false);
                        }
                        break;
                    }
            }

        }
    }
}