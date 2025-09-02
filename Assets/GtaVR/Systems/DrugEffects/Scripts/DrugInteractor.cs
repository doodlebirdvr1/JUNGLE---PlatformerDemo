using UnityEngine;
using Interactions;
using Core.Networking;
public class DrugInteractor : MultiGripInteractor<IDrug>
{
    protected override void Start()
    {
        base.Start();
        OnDetected += OnDrugDetected;
    }

    private void OnDestroy()
    {
        OnDetected -= OnDrugDetected;
    }

    private void OnDrugDetected(IDrug drug)
    {
        drug.Interact(this);
    }
}
