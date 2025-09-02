using UnityEngine;

namespace Core.Networking
{
    [RequireComponent(typeof(AudioSource))]
    public class VRHandImpactSound : MonoBehaviour
    {
        [Header("Impact Settings")]
        [SerializeField] private float impactThreshold = 0.1f; // Minimum velocity to trigger sound
        [SerializeField] private float minTimeBetweenImpacts = 0.2f; // Minimum time between impact sounds
        [SerializeField] private LayerMask groundLayer; // Layer mask for ground detection

        [Header("Sound Settings")]
        [SerializeField] private AudioClip[] impactSounds; // Array of possible impact sounds
        [SerializeField] private float minPitch = 0.9f;
        [SerializeField] private float maxPitch = 1.1f;
        [SerializeField] private float minVolume = 0.5f;
        [SerializeField] private float maxVolume = 1f;

        private AudioSource audioSource;
        private float lastImpactTime;
        private Vector3 lastPosition;
        private bool wasGrounded;
        public float groundCheckDistance = 0.1f;

        private void Start()
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                Debug.LogError("AudioSource component is missing on " + gameObject.name);
                enabled = false;
                return;
            }

            lastPosition = transform.position;
        }

        private void Update()
        {
            // Calculate velocity
            Vector3 currentPosition = transform.position;
            Vector3 velocity = (currentPosition - lastPosition) / Time.deltaTime;
            lastPosition = currentPosition;

            // Check for ground impact
            bool isGrounded = CheckGrounded();
            
            if (isGrounded && !wasGrounded && velocity.magnitude > impactThreshold)
            {
                PlayImpactSound(velocity.magnitude);
            }

            wasGrounded = isGrounded;
        }

        private bool CheckGrounded()
        {
            // Raycast downward to check for ground
            return Physics.Raycast(transform.position, Vector3.down, groundCheckDistance, groundLayer);
        }

        private void PlayImpactSound(float impactVelocity)
        {
            if (Time.time - lastImpactTime < minTimeBetweenImpacts)
                return;

            lastImpactTime = Time.time;

            if (impactSounds == null || impactSounds.Length == 0)
                return;

            // Select random sound from array
            AudioClip selectedSound = impactSounds[Random.Range(0, impactSounds.Length)];
            
            // Adjust volume based on impact velocity
            float volumeMultiplier = Mathf.Clamp01(impactVelocity / 5f); // Normalize velocity to 0-1 range
            float volume = Mathf.Lerp(minVolume, maxVolume, volumeMultiplier);
            
            // Set random pitch
            audioSource.pitch = Random.Range(minPitch, maxPitch);
            audioSource.volume = volume;
            audioSource.PlayOneShot(selectedSound);
        }
    }
} 