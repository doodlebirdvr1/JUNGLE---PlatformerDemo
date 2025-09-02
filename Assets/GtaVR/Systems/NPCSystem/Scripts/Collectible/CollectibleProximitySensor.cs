public class CollectibleProximitySensor : ProximitySensor<ICollectible>
{
    protected override void OnEnter(ICollectible collectible)
    {
        collectible.Collect(networkObject);
    }

    protected override void OnExit(ICollectible obj)
    {
        // No cleanup needed for collectibles
    }
}