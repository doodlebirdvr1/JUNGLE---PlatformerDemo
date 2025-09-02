using Core.Locomotion;
using Fusion;
using System.Collections;
using UnityEngine;

public class DrugEffectHandler : MonoBehaviour
{
    [Header("Effect Settings")]
    [SerializeField] private float effectDuration = 10f;
    [SerializeField] private float dragMultiplier = 40f; // Higher value = more drag = slower movement
    [SerializeField] private float minimumDrag = 1f; // Minimum drag value to ensure effect works even with zero drag

    [Header("References")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip drinkingSound;

    private bool isInteractionActive = false;
    private float originalDrag;
    private bool hadZeroDrag = false;

    // [SerializeField]
    // private Drunk drunkEffect;
    private bool isDrunkEffectAvailable = true;

    [SerializeField]
    GameObject networkedDrugEffectPrefab;

    private NetworkObject spawnedEffect;

    // Call this method when the player drinks a beverage
    public void ConsumeDrug(IDrug drug)
    {
        RemoveDrug(drug);
        StartCoroutine(ApplyDizzyEffect());
    }

    private void RemoveDrug(IDrug drug)
    {
        if (drug is DrugInteraction drugInteraction)
        {
            //use the runner before removing it to spawn an effect
            if (Player.Instance != null)
            {
                Vector3 spawnPosition = Player.Instance.transform.position + new Vector3(0f, 1f, 0f);
                spawnedEffect = drugInteraction.basicGrabbable.NetworkObject.Runner.Spawn(networkedDrugEffectPrefab, spawnPosition, Quaternion.identity, drugInteraction.basicGrabbable.NetworkObject.InputAuthority);
            }
            //remove the grabbed Object
            drugInteraction.basicGrabbable.NetworkObject.Runner.Despawn(drugInteraction.basicGrabbable.NetworkObject);
        }
    }

    private IEnumerator ApplyDizzyEffect()
    {
        isInteractionActive = true;

        // Play drinking sound
        if (audioSource != null && drinkingSound != null)
        {
            audioSource.PlayOneShot(drinkingSound);
        }

        //// Apply drag effect for slow motion
        //if (Player.Instance != null)
        //{
        //    Rigidbody playerRb = Player.Instance.GetComponent<Rigidbody>();
        //    if (playerRb != null)
        //    {
        //        originalDrag = playerRb.drag;
        //        hadZeroDrag = originalDrag < minimumDrag;

        //        // If original drag is too low, use minimum drag as base
        //        float baseDrag = hadZeroDrag ? minimumDrag : originalDrag;
        //        playerRb.drag = baseDrag * dragMultiplier;
        //    }
        //}

        float elapsedTime = 0f;

        //Apply Drunk effect
        while (elapsedTime < effectDuration)
        {
            float normalizedTime = elapsedTime / effectDuration;

            // Calculate effect intensity (stronger at start, gradually decreasing)
            float intensity = Mathf.Lerp(1f, 0f, normalizedTime);

            // Apply visual effects
            // if (isDrunkEffectAvailable && drunkEffect != null)
            // {
            //     drunkEffect.settings.drunkenness = 1;
            //     drunkEffect.settings.distortion = intensity * 0.4f;
            //     drunkEffect.settings.aberration = intensity * 8f;
            // }

            elapsedTime += Time.unscaledDeltaTime;
            yield return null;
        }

        // Reset effects
        ResetEffects();
        isInteractionActive = false;
    }

    private void ResetEffects()
    {
        // Reset visual effect
        // if (isDrunkEffectAvailable && drunkEffect != null)
        // {
        //     drunkEffect.settings.drunkenness = 0;
        //     drunkEffect.settings.distortion = 0;
        //     drunkEffect.settings.aberration = 0;
        // }

        //// Reset drag
        //if (Player.Instance != null)
        //{
        //    Rigidbody playerRb = Player.Instance.GetComponent<Rigidbody>();
        //    if (playerRb != null)
        //    {
        //        // If original drag was zero, set it back to zero
        //        playerRb.drag = hadZeroDrag ? 0f : originalDrag;
        //    }
        //}

        // Despawn the networked effect if it exists
        if (spawnedEffect != null)
        {
            spawnedEffect.Runner.Despawn(spawnedEffect);
            spawnedEffect = null;
        }
    }
}
