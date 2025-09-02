using UnityEngine;
using Fusion;
using Core.Locomotion;
using DG.Tweening;
using NaughtyAttributes;

public class NetworkedDrugEffect : NetworkBehaviour
{
    [Header("Effect Settings")]
    [SerializeField] private float effectDuration = 10f;
    [SerializeField] private Vector3 offset = new Vector3(0f, 1f, 0f); // 1 meter up
    [SerializeField] private float rotationSpeed = 50f;
    [SerializeField] private float bobSpeed = 2f;
    [SerializeField] private float bobHeight = 0.2f;

    [Header("Scale Animation")]
    [SerializeField] private float scaleUpDuration = 0.5f;
    [SerializeField] private float scaleDownDuration = 0.5f;
    [SerializeField] private Vector3 maxScale = new Vector3(1f, 1f, 1f);
    [SerializeField] private Vector3 minScale = new Vector3(0.1f, 0.1f, 0.1f);

    private Transform playerTransform;
    private Vector3 startPosition;
    private float startTime;
    private Sequence scaleSequence;

    public override void Spawned()
    {
        PlayScaleAnimation();

    }

    public void PlayScaleAnimation()
    {
        // Kill any existing sequence
        scaleSequence?.Kill();

        // Create new sequence
        scaleSequence = DOTween.Sequence();

        // Scale up
        scaleSequence.Append(transform.DOScale(maxScale, scaleUpDuration)
            .SetEase(Ease.OutBack));

        // Scale down
        scaleSequence.Append(transform.DOScale(minScale, scaleDownDuration)
            .SetEase(Ease.InBack));

        // On complete, despawn
        scaleSequence.OnComplete(() => {
            if (Object != null && Object.IsValid)
            {
                Runner.Despawn(Object);
            }
        });
    }

    public override void Despawned(NetworkRunner runner, bool hasState)
    {
        // Kill any active tweens
        scaleSequence?.Kill();
        scaleSequence = null;
        
        // Clean up
        playerTransform = null;
    }
}
