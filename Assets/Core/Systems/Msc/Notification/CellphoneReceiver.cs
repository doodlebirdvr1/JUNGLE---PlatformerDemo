using DeliverySystem;
using Interactions;
using Notification;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CellphoneReceiver : MonoBehaviour
{
    [SerializeField]
    private List<Grabber> _grabbers;
    [SerializeField]
    private TextMeshProUGUI _messageText;
    [SerializeField]
    private DeliverySystem.Compass _compass;

    // Start is called before the first frame update
    void Start()
    {
        foreach (Grabber grabber in _grabbers)
        {
            grabber.OnGrabbed += Grabber_OnGrabbed;
            grabber.OnReleased += Grabber_OnReleased;
        }
    }

    private void OnDestroy()
    {
        foreach (Grabber grabber in _grabbers)
        {
            grabber.OnGrabbed -= Grabber_OnGrabbed;
            grabber.OnReleased -= Grabber_OnReleased;
        }
    }

    private void Grabber_OnGrabbed(IGrabbable grabbable)
    {
        if (grabbable is NetworkGrabbable basicGrabbable)
        {
            if (basicGrabbable.TryGetComponent(out ItextMessageSender messageSender))
            {
                messageSender.OnMessageSent += MessagerSender_OnMessageSent;
            }

            if (basicGrabbable.TryGetComponent(out IDeliverable deliverable))
            {
                if (deliverable.receiver != null)
                {
                    Deliverable_OnInitialized(deliverable);
                }
                else
                {
                    deliverable.OnInitialized += Deliverable_OnInitialized;
                }
            }
        }
    }

    private void Grabber_OnReleased(IGrabbable grabbable)
    {
        if (grabbable is NetworkGrabbable basicGrabbable)
        {
            if (basicGrabbable.TryGetComponent(out ItextMessageSender messageSender))
            {
                messageSender.OnMessageSent -= MessagerSender_OnMessageSent;
            }

            if (basicGrabbable.TryGetComponent(out IDeliverable deliverable))
            {
                deliverable.OnInitialized -= Deliverable_OnInitialized;
                _compass.Clear();
            }
        }
    }

    private void MessagerSender_OnMessageSent(string message)
    {
        _messageText.text = message;
    }

    private void Deliverable_OnInitialized(IDeliverable deliverable)
    {
        _compass.SetTarget(deliverable.receiver);
    }
}
