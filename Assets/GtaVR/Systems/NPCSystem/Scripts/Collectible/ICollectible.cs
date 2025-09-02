using Fusion;
using Interactions;
using UnityEngine;

public interface ICollectible : IDetectable
{
    public NetworkObject NetworkObject { get; }
    void Collect(NetworkObject collector);
}