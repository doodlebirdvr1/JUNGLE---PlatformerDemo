using UnityEngine;

[System.Serializable]
public class DropTableEntry<T>
{
    public T item;
    [Min(0)] public float weight = 1f;
}