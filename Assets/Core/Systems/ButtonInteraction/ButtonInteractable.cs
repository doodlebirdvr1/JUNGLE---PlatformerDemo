using Interactions;
using UnityEngine;

namespace Core.Systems.ButtonInteraction
{
    public abstract class ButtonInteractable : MonoBehaviour, IDetectable
    {
        protected bool IsInitialized = false;

        protected virtual void Start()
        {
            Initialize();
        }

        protected virtual void Initialize()
        {
            if (IsInitialized) return;
            IsInitialized = true;
        }

        public virtual void Interact(ButtonInteractor interactor)
        {
            if (!IsInitialized)
            {
                Initialize();
            }
        }

       

        public virtual bool IsValid()
        {
            return IsInitialized;
        }

        public virtual void OnHoverEnter()
        {
            // Override in derived classes if needed
        }

        public virtual void OnHoverExit()
        {
            // Override in derived classes if needed
        }
    }
}