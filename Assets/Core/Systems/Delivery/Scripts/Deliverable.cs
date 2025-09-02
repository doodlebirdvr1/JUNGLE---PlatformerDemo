using Interactions;
using Notification;
using System.Collections;
using System.Collections.Generic;
using TradeSystem;
using UnityEngine;
using WantedSystem;
using static DeliverySystem.IDeliverable;
using static Notification.ItextMessageSender;

namespace DeliverySystem
{
    public class Deliverable : MonoBehaviour, IDeliverable, ItextMessageSender
    {
        [SerializeField]
        private DeliverableData _deliverableData;
        [SerializeField]
        private SellableItem _item;
        [SerializeField]
        private NetworkGrabData _grabbableData;
        [SerializeField]
        private TickTimer _timer;
        [SerializeField]
        private float _tick = 1;
        [SerializeField]
        private DeliveryData _deliveryData;

        public IItem item => _item;
        public IDeliveryReceiver receiver { get; private set; }
        public float timer { get; private set; }

        public event TimerUpdateHandler OnTimerUpdated;
        public event MessageHandler OnMessageSent;
        public event InitializeHandler OnInitialized;

        protected void Start()
        {
            _timer.OnTimerUpdated += TimerUpdated;
            _item.OnGrabbed += Initialize;
            _item.OnReleased += Expire;
        }

        private void OnDestroy()
        {
            _timer.Stop();
            _timer.OnTimerUpdated -= TimerUpdated;
            _item.OnGrabbed -= Initialize;
            _item.OnReleased -= Expire;
        }

        public void Initialize()
        {
            if (GameServiceManager.TryGetService(out DeliveryService deliveryService, OnServiceReceived))
            {
                OnServiceReceived(deliveryService);
            }
        }

        public void Approve()
        {
            if (_deliveryData.state != DeliveryState.None)
            {
                return;
            }
            _deliveryData.state = DeliveryState.Delivered;
            DelayedDestruction();
        }

        public void Expire()
        {
            //also triggered by dropping item after delivery/expiration so guarding
            if (_deliveryData.state != DeliveryState.None)
            {
                return;
            }
            _deliveryData.state = DeliveryState.Expired;
            DelayedDestruction();
        }

        public void TimerUpdated(float time)
        {
            timer -= time;
            OnTimerUpdated?.Invoke(timer);
       
            if(!_deliveryData.isValid)
            {
                return; 
            }

            if (_deliveryData.state == DeliveryState.None)
            {
                OnMessageSent?.Invoke(_deliverableData.messagePrefix + timer.ToString());
            }

            if (timer <= 0)
            {
                if (_deliveryData.state == DeliveryState.None)
                {
                    Expire();
                }
                else
                {
                    Destroy();
                }
            }
        }

        private void DelayedDestruction()
        {
            if (_item.grabber != null)
            {
                //blocking validity check to not regrab it
                _item.grabber.Release();
            }
            _grabbableData.isGrabbed = true;
            timer = _deliverableData.destructionDelay;
            receiver.Deselect(this);
            OnMessageSent?.Invoke("");
        }

        private void Destroy()
        {
            if (_grabbableData.isValid && _grabbableData.HasStateAuthority)
            {
                if (GameServiceManager.TryGetService(out DeliveryService deliveryService, OnServiceReceived))
                {
                    deliveryService.EndMission();
                }
                _grabbableData.Runner.Despawn(_grabbableData.Object);
            }
        }

        public void OnServiceReceived(IService service)
        {
            if (service is DeliveryService deliveryService && deliveryService.TryGetDeliveryReceiver(out DeliveryReceiver deliveryReceiver))
            {
                receiver = deliveryReceiver;
                receiver.Select(this);

                timer = _deliverableData.deliveryTime;
                _timer.Run(_tick);
                deliveryService.StartMission();
                OnInitialized?.Invoke(this);
            }
        }
    }
}