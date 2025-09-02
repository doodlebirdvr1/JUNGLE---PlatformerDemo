using System.Collections;
using Core.Networking;
using Interactions;
using UnityEngine;

public class InteractableDetectionHandler : DetectionHandler<IInteractable>
{
    public NetworkHand hand;
    
    protected override void Start()
    {
        base.Start();
        OnDetected += OnInteractableDetected;
        
        //this can even bbe moved to only happen on input as "if you are not grabbing there's really no point checking
        if (_tick != null)
        {
            StopCoroutine(_tick);
        }
        _tick = StartCoroutine(Tick());
    }

    private void OnDestroy()
    {
        OnDetected -= OnInteractableDetected;
    }

    private void OnInteractableDetected(IInteractable interactable)
    {
        interactable.Interact(gameObject);
    }

    protected override IEnumerator Tick()
    {
        while (true)
        {
            yield return new WaitForSeconds(_detectionFrequency);
            //if a grab action was triggered, check if there's an IInteractable nearby
            if ((_autoDetect || UpdateInput()) && TryDetect(out IInteractable interactable))
            {
                interactable.Interact(gameObject);
            }
        }
    }
    
    /// <summary>
    /// Input for grabbing and releasing
    /// </summary>
    /// <returns></returns>
    private bool UpdateInput()
    {
        if (hand.Object.HasStateAuthority && hand.LocalHardwareHand.isGrabbing)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
