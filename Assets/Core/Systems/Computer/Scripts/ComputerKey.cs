using Core.Systems.ButtonInteraction;
using UnityEngine;

namespace Core.Systems.Computer
{
    [RequireComponent(typeof(ButtonInteractable))]
    public class ComputerKey : MonoBehaviour
    {
        [Header("Visual Feedback")]
        [SerializeField] private Material defaultMaterial;
        [SerializeField] private Material hoverMaterial;
        [SerializeField] private Material pressedMaterial;
        [SerializeField] private float pressAnimationDuration = 0.1f;

        private MeshRenderer meshRenderer;
        private ButtonInteractable interactable;
        private Material currentMaterial;
        private Vector3 originalScale;
        private Vector3 pressedScale;

        private void Start()
        {
            meshRenderer = GetComponent<MeshRenderer>();
            interactable = GetComponent<ButtonInteractable>();
            originalScale = transform.localScale;
            pressedScale = originalScale * 0.9f;

            // Set initial material
            currentMaterial = defaultMaterial;
            meshRenderer.material = currentMaterial;
        }

        public void OnHoverEnter()
        {
            if (currentMaterial != pressedMaterial)
            {
                currentMaterial = hoverMaterial;
                meshRenderer.material = currentMaterial;
            }
        }

        public void OnHoverExit()
        {
            if (currentMaterial != pressedMaterial)
            {
                currentMaterial = defaultMaterial;
                meshRenderer.material = currentMaterial;
            }
        }

        public void OnPress()
        {
            currentMaterial = pressedMaterial;
            meshRenderer.material = currentMaterial;
            transform.localScale = pressedScale;
        }

        public void OnRelease()
        {
            currentMaterial = defaultMaterial;
            meshRenderer.material = currentMaterial;
            transform.localScale = originalScale;
        }
    }
} 