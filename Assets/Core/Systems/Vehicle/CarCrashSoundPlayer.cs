using UnityEngine;
using Fusion;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Rendering.PostProcessing;

namespace Vehicle
{
    public class CarCrashSoundPlayer : NetworkBehaviour
    {
        [System.Serializable]
        public struct CrashSound
        {
            public float minImpact;
            public List<AudioClip> soundClips;
        }

        [Header("Crash Settings")]
        public List<CrashSound> crashSounds = new List<CrashSound>();
        public float cooldownDuration = 0.5f;
        [MinMax(0, 1)]
        public float minSpeedLossPercent = 0.3f;

        [Header("Volume Settings")]
        public AnimationCurve volumeByImpact;

        [Header("Pitch Randomization")]
        public float minPitch = 0.95f;
        public float maxPitch = 1.05f;

        private bool _isOnCooldown = false;

        private Vector3 _previousVelocity;
        private Rigidbody _rb;

        private void Start()
        {
            TryGetComponent(out _rb);

        }

        private void FixedUpdate()
        {

            _previousVelocity = _rb.linearVelocity;

        }

        private void OnCollisionEnter(Collision collision)
        {
            if (!HasStateAuthority || _isOnCooldown || crashSounds.Count == 0)
                return;


            Vector3 currentVelocity = _rb.linearVelocity;

            Vector3 moveDir = _previousVelocity.normalized;

            float speedBefore = Vector3.Dot(_previousVelocity, moveDir);
            float speedAfter = Vector3.Dot(currentVelocity, moveDir);
            float speedLost = speedBefore - speedAfter;

            if (speedBefore < 0.1f)
                return;

            float lossPercentage = speedLost / speedBefore;

            if (lossPercentage < minSpeedLossPercent)
                return;

            float impactForce = collision.relativeVelocity.magnitude;

            if (TrySelectCrashSound(impactForce, out int soundIndex, out int clipIndex))
            {
                RPC_PlayCrashSound(impactForce, soundIndex, clipIndex);
                StartCoroutine(Cooldown());
            }
        }

        [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
        private void RPC_PlayCrashSound(float impactForce, int soundIndex, int clipIndex)
        {
            if (soundIndex < 0 || soundIndex >= crashSounds.Count)
                return;

            CrashSound crashSound = crashSounds[soundIndex];
            if (clipIndex < 0 || clipIndex >= crashSound.soundClips.Count)
                return;

            AudioClip clip = crashSound.soundClips[clipIndex];
            float volume = volumeByImpact.Evaluate(impactForce);
            float pitch = Random.Range(minPitch, maxPitch);

            SFXPlayer.Instance.Play3D(clip, transform.position, volume, pitch);
        }

        private bool TrySelectCrashSound(float impact, out int soundIndex, out int clipIndex)
        {
            soundIndex = -1;
            clipIndex = -1;
            float bestThreshold = float.MinValue;

            for (int i = 0; i < crashSounds.Count; i++)
            {
                if (impact >= crashSounds[i].minImpact && crashSounds[i].minImpact > bestThreshold)
                {
                    soundIndex = i;
                    bestThreshold = crashSounds[i].minImpact;
                }
            }

            if (soundIndex >= 0 && crashSounds[soundIndex].soundClips.Count > 0)
            {
                var clips = crashSounds[soundIndex].soundClips;
                clipIndex = Random.Range(0, clips.Count);
                return true;
            }

            return false;
        }

        private IEnumerator Cooldown()
        {
            _isOnCooldown = true;
            yield return new WaitForSeconds(cooldownDuration);
            _isOnCooldown = false;
        }
    }
}