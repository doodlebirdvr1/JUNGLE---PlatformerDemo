using UnityEngine;

public class Mirror : MonoBehaviour
{
    [SerializeField] private Camera mirrorCamera;
    [SerializeField] private RenderTexture mirrorTexture;
    [SerializeField] private Material mirrorMaterial;
    [SerializeField] private int textureSize = 1024;

    private void Start()
    {
        // Create render texture if not assigned
        if (mirrorTexture == null)
        {
            mirrorTexture = new RenderTexture(textureSize, textureSize, 24);
            mirrorTexture.antiAliasing = 2;
        }

        // Set up mirror camera
        if (mirrorCamera == null)
        {
            mirrorCamera = GetComponentInChildren<Camera>();
        }

        if (mirrorCamera != null)
        {
            mirrorCamera.targetTexture = mirrorTexture;
            mirrorCamera.enabled = true;
        }

        // Set up mirror material
        if (mirrorMaterial != null)
        {
            mirrorMaterial.mainTexture = mirrorTexture;
        }
    }

    private void LateUpdate()
    {
        if (mirrorCamera != null)
        {
            // Get the main camera (player's VR camera)
            Camera mainCamera = Camera.main;
            if (mainCamera != null)
            {
                // Calculate the position of the mirror camera
                Vector3 mirrorPos = transform.position;
                Vector3 mainCamPos = mainCamera.transform.position;
                
                // Calculate the reflection
                Vector3 dirToMainCam = mainCamPos - mirrorPos;
                Vector3 reflectedDir = Vector3.Reflect(dirToMainCam, transform.forward);
                
                // Position the mirror camera
                mirrorCamera.transform.position = mirrorPos;
                mirrorCamera.transform.rotation = Quaternion.LookRotation(reflectedDir);
            }
        }
    }

    private void OnDestroy()
    {
        // Clean up render texture
        if (mirrorTexture != null)
        {
            mirrorTexture.Release();
        }
    }
} 