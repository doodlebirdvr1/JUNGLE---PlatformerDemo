using UnityEngine;
using Fusion;


[RequireComponent(typeof(NetworkObject))]
[RequireComponent(typeof(NetworkTransform))]
//[RequireComponent(typeof(NetworkRigidbody))]
[RequireComponent(typeof(UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable))]
[RequireComponent(typeof(Rigidbody))]
public class NetworkedGrabbablePrefab : MonoBehaviour
{
    private void Reset()
    {
        // Set up NetworkObject
        var networkObject = GetComponent<NetworkObject>();
        networkObject.name = "NetworkedGrabbable";

        // Set up NetworkTransform
        var networkTransform = GetComponent<NetworkTransform>();
      //  networkTransform.datas = InterpolationDataSources.Predicted;
       // networkTransform.InterpolationMultiplier = 1f;

        // Set up NetworkRigidbody
       // var networkRigidbody = GetComponent<NetworkRigidbody>();
       // networkRigidbody.InterpolationDataSource = InterpolationDataSources.Predicted;
       // networkRigidbody.InterpolationMultiplier = 1f;

        // Set up Rigidbody
        var rigidbody = GetComponent<Rigidbody>();
        rigidbody.useGravity = true;
        rigidbody.isKinematic = false;
        rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
        rigidbody.collisionDetectionMode = CollisionDetectionMode.Continuous;

        // Set up XRGrabInteractable
        var grabInteractable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        grabInteractable.movementType = UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable.MovementType.Instantaneous;
        grabInteractable.throwOnDetach = true;
        grabInteractable.throwSmoothingDuration = 0.1f;
        grabInteractable.throwVelocityScale = 1f;
        grabInteractable.throwAngularVelocityScale = 1f;

        // Add NetworkedGrabbable component
        if (!TryGetComponent<NetworkedGrabbable>(out _))
        {
            gameObject.AddComponent<NetworkedGrabbable>();
        }

        // Add a collider if none exists
        if (!TryGetComponent<Collider>(out _))
        {
            var boxCollider = gameObject.AddComponent<BoxCollider>();
            boxCollider.size = Vector3.one;
            boxCollider.center = Vector3.zero;
        }
    }
} 