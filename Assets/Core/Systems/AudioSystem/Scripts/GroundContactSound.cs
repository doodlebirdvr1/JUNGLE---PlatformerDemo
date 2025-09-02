using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class GroundContactSound : MonoBehaviour
{
    [SerializeField] private AudioClip dropSound;
    [SerializeField] private float minVelocityForSound = 0.5f;
    [SerializeField] private float maxVelocityForSound = 10f;
    [SerializeField] private float minPitch = 0.8f;
    [SerializeField] private float maxPitch = 1.2f;

    private AudioSource audioSource;
    private Rigidbody rb;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        rb = GetComponent<Rigidbody>();

        if (audioSource == null)
        {
            Debug.LogWarning("No AudioSource found on " + gameObject.name);
        }

        if (rb == null)
        {
            Debug.LogWarning("No Rigidbody found on " + gameObject.name);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            PlayDropSound();
        }
    }

    private void PlayDropSound()
    {
        if (audioSource == null || dropSound == null) return;

        audioSource.PlayOneShot(dropSound);


        // Calculate velocity magnitude
        float velocityMagnitude = rb != null ? rb.linearVelocity.magnitude : 0f;

        // Only play sound if velocity is within range
        if (velocityMagnitude >= minVelocityForSound && velocityMagnitude <= maxVelocityForSound)
        {
            // Calculate pitch based on velocity
            float velocityRatio = Mathf.InverseLerp(minVelocityForSound, maxVelocityForSound, velocityMagnitude);
            float pitch = Mathf.Lerp(minPitch, maxPitch, velocityRatio);

            // Set pitch and play sound
            audioSource.pitch = pitch;
        }
    }
} 