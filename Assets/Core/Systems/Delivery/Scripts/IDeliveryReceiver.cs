using DeliverySystem;
using Interactions;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IDeliveryReceiver: IDetectable, ICompassTarget
{
    public void Select(IDeliverable deliveriable);
    public void Deselect(IDeliverable deliveriable);

}
