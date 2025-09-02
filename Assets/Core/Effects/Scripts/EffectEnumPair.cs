using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class EffectEnumPair<T> where T : Enum
{
    public T State;
    public Effect effect;
}
