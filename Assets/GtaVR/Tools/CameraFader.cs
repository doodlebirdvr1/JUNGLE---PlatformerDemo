using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using PlayerServices;
using NaughtyAttributes;

namespace Tools
{
    public class CameraFader : MonoBehaviour, IService
    {
        private MeshRenderer overlayRenderer;
        private GameObject plane;
        private Camera cam;

        [Header("Fade Settings")]
        [SerializeField] private float maxDimPercentage = 1f; // Maximum dimming percentage (0-1)
        [SerializeField] private float currentDimPercentage = 0f; // Current dimming percentage

        public UnityEvent onFadeStartedEvent;
        public UnityEvent onFadeEndedEvent;

        private void Awake()
        {
            cam = GetComponent<Camera>();

            // Create and configure the overlay plane
            plane = GameObject.CreatePrimitive(PrimitiveType.Plane);
            Destroy(plane.GetComponent<Collider>());  // Remove the collider
            overlayRenderer = plane.GetComponent<MeshRenderer>();
            overlayRenderer.receiveShadows = false;
            overlayRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            // Create a transparent material using UI/Default shader which is better suited for simple overlays
            Material fadeMaterial = new Material(Shader.Find("UI/Default"));
            fadeMaterial.color = new Color(0f, 0f, 0f, 0f); // Initially fully transparent
            fadeMaterial.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            fadeMaterial.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            fadeMaterial.SetInt("_ZWrite", 0);
            fadeMaterial.renderQueue = 3000;
            overlayRenderer.material = fadeMaterial;

            // Initially deactivate the plane
            plane.SetActive(false);
        }

        private void Start()
        {
            // Register this service
            GameServiceManager.RegisterService(this);
        }

        private void OnDestroy()
        {
            GameServiceManager.UnregisterService(this);
        }
        
        [Button]
        public void FadeOutCamera(float duration = 0.3f)
        {
            plane.SetActive(true);
            StartCoroutine(FadeOverlay(currentDimPercentage, maxDimPercentage, duration));
        }

        [Button]
        public void FadeInCamera(float duration = 0.3f)
        {
            plane.SetActive(true);
            StartCoroutine(FadeOverlay(currentDimPercentage, 0f, duration));
        }

        public void FadeToPercentage(float targetPercentage, float duration = 0.3f)
        {
            if (targetPercentage < 0f) targetPercentage = 0f;
            if (targetPercentage > maxDimPercentage) targetPercentage = maxDimPercentage;

            plane.SetActive(true);
            StartCoroutine(FadeOverlay(currentDimPercentage, targetPercentage, duration));
        }

        private IEnumerator FadeOverlay(float startAlpha, float endAlpha, float duration)
        {
            onFadeStartedEvent?.Invoke();
            float elapsed = 0f;

            while (elapsed < duration)
            {
                float newAlpha = Mathf.Lerp(startAlpha, endAlpha, elapsed / duration);
                currentDimPercentage = newAlpha;
                overlayRenderer.material.color = new Color(0f, 0f, 0f, newAlpha);
                elapsed += Time.deltaTime;
                yield return null;
            }

            currentDimPercentage = endAlpha;
            overlayRenderer.material.color = new Color(0f, 0f, 0f, endAlpha);

            // Deactivate the plane if fully transparent
            if (endAlpha == 0)
            {
                plane.SetActive(false);
            }

            onFadeEndedEvent?.Invoke();
        }

        private void LateUpdate()
        {
            if (plane.activeSelf)
            {
                float pos = cam.nearClipPlane + 0.01f;
                float h = Mathf.Tan(cam.fieldOfView * Mathf.Deg2Rad * 0.5f) * pos * 2f;
                plane.transform.position = cam.transform.position + cam.transform.forward * pos;
                plane.transform.LookAt(cam.transform);
                plane.transform.Rotate(90.0f, 0.0f, 0.0f);
                plane.transform.localScale = new Vector3(h * cam.aspect, 1f, h);
                plane.transform.parent = cam.transform;
            }
        }
    }
}