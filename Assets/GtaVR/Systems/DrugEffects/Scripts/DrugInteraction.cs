using Interactions;
using NaughtyAttributes;
using UnityEngine;
using Fusion;
using PlayerServices;
using PlayerServices.Players;

/// <summary>
/// Handles drug/drinking interactions in the VR environment. This script:
/// - Manages the consumption of drug/drink items through VR grabbing
/// - Applies visual effects (drunkenness, distortion, aberration) using the SpiceUp.Drunk package
/// - Modifies Rigidbody drag to simulate intoxication
/// - Plays drinking sound effects
/// - Automatically destroys the consumed item after effects wear off
/// Effects last for a configurable duration and gradually fade out over time.
/// </summary>
///TODO: refactor to become a child of item
public class DrugInteraction : NetworkBehaviour, IDrug
{
    [Header("References")]
    public NetworkGrabbable basicGrabbable;
    [SerializeField]
    private NetworkGrabData _grabData;

    public void Interact(DrugInteractor drugInteractor)
    {
        foreach (Grabber grabber in drugInteractor.grabbers)
        {
            //Check if the drug is grabbed
            if ((grabber.grabbable is NetworkGrabbable grabbedGrabbable) && grabbedGrabbable == basicGrabbable && _grabData.isGrabbed)
            {
                //Check the input trigger
                if (grabber.hand.HandCommand.triggerAxisCommand > 0.5f)
                {
                    //Start interaction
                    OnDrugConsumed();
                }
            }
        }
    }

    public bool IsValid()
    {
        return _grabData.isValid;
    }

    [Button]
    // Call this method when the player drinks a beverage
    public void OnDrugConsumed()
    {
        if(GameServiceManager.TryGetService(out PlayerService playerService))
        {
            if(playerService.TryGetLocalPlayerController(out PlayerController localPlayerController))
            {
                localPlayerController.drugConsumptionHandler.ConsumeDrug(this);
            }
        }
    }
}
