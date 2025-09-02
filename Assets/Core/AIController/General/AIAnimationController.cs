using System.Collections;
using UnityEngine;

namespace AI
{
    public class AIAnimationController : MonoBehaviour
    {
        private static readonly int IsWalking = Animator.StringToHash(WALKING_ID);
        private static readonly int IsCatching = Animator.StringToHash(CATCHING_ID);
        private static readonly int IsCallingForHelp = Animator.StringToHash(CALLING_FOR_HELP_ID);
        private const string CATCHING_ID = "IsCatching";
        private const string WALKING_ID = "IsWalking";
        private const string CALLING_FOR_HELP_ID = "IsCallingForHelp";

        [SerializeField]
        private AIController _controller;
        [SerializeField]
        private Animator _animator;
        [SerializeField]
        private RagdollActivator _ragdollActivator;
        [SerializeField] 
        private Effect _smokePrefab;

        void Start()
        {
            _controller.OnSpawned += Controller_OnStateChanged;
            _controller.OnStateChanged += Controller_OnStateChanged;
        }

        private void OnDestroy()
        {
            if (_controller != null)
            {
                _controller.OnSpawned -= Controller_OnStateChanged;
                _controller.OnStateChanged -= Controller_OnStateChanged;
            }
        }

        private void Controller_OnStateChanged(State state)
        {
            switch (state)
            {
                case State.Idle:
                    {
                        ResetAnimation();
                        break;
                    }
                case State.Chasing:
                case State.Walking:
                    {
                        ResetAnimation();
                        _animator.SetBool(IsWalking, true);
                        break;
                    }
                case State.Catching:
                    {
                        ResetAnimation();
                        _animator.SetBool(IsCatching, true);
                        break;
                    }
                case State.CallingForHelp:
                    {
                        ResetAnimation();
                        _animator.SetBool(IsCallingForHelp, true);
                        break;
                    }
                case State.Dead:
                    {
                        _ragdollActivator.SetRagdollState(true, _controller.GetPendingRagdollForce());
                        Invoke(nameof(RemoveDeadBody), _controller.aiData.despawnTime);
                    }
                    break;
            }
        }

        private void ResetAnimation()
        {
            _animator.SetBool(IsWalking, false);
            _animator.SetBool(IsCatching, false);
            _animator.SetBool(IsCallingForHelp, false);
        }
        
        private void RemoveDeadBody()
        {
            EffectPool.Instance?.PlayEffect(_smokePrefab, _ragdollActivator.transform.position);
            StartCoroutine(DespawnAI());
        }

        private IEnumerator DespawnAI()
        {
            float duration = 0.5f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }

            duration = 0.2f;
            elapsed = 0f;
            Vector3 originalScale = _ragdollActivator.transform.localScale;
            Vector3 targetScale = Vector3.zero;

            _ragdollActivator.SetRagdollState(false);

            while (elapsed < duration)
            {
                _ragdollActivator.transform.localScale = Vector3.Lerp(originalScale, targetScale, elapsed / duration);
                elapsed += Time.deltaTime;
                yield return null;
            }

            _ragdollActivator.transform.localScale = originalScale;
            _ragdollActivator.ResetRagdollPose();
            gameObject.SetActive(false);
        }

    }
}