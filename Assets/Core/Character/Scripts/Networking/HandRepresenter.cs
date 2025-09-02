using Core.Shared;
using UnityEngine;

namespace Core.Networking
{
    public class HandRepresenter : MonoBehaviour
    {
        public Animator animator;

        public bool isLeftHand = false;

        private void Awake()
        {
            if (animator == null)
            {
                animator = GetComponent<Animator>();
            }
        }

        public void SetHandCommand(HandCommand command)
        {
            var gripVal = command.gripAxisCommand;
            var triggerVal = command.triggerAxisCommand;
            var thumbVal = command.thumbAxisCommand;

            if (isLeftHand)
            {
                animator.SetFloat("Pinky.L", gripVal);
                animator.SetFloat("Index.L", triggerVal);
                animator.SetFloat("Thumb.L", thumbVal);
            }
            else
            {
                animator.SetFloat("Pinky.R", gripVal);
                animator.SetFloat("Index.R", triggerVal);
                animator.SetFloat("Thumb.R", thumbVal);
            }


        }
    }
}