using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IPushable 
{
    public float additionalPushMultiplier { get; }
    public void Impulse(Vector3 force);
}
