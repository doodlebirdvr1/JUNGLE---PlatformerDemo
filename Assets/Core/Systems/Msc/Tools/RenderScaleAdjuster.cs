using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering;
using UnityEngine.XR;

public class RenderScaleAdjuster : MonoBehaviour
{
    [Header("Render Scale Settings")]
    [SerializeField] private float minRenderScale = 0.5f;
    [SerializeField] private float maxRenderScale = 2.0f;
    [SerializeField] private float defaultRenderScale = 1.0f;
    
    public float targetRenderScale = 0.9f;
    private UniversalRenderPipelineAsset urpAsset;

    private void Start()
    {
        // Get the current URP asset
        urpAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
        if (urpAsset == null)
        {
            Debug.LogError("No Universal Render Pipeline Asset found in Graphics Settings!");
            return;
        }

        CheckQuest2DeviceAndSetRenderScale();
    }

    private void CheckQuest2DeviceAndSetRenderScale()
    {
        if( OVRPlugin.GetSystemHeadsetType() == OVRPlugin.SystemHeadset.Oculus_Quest_2)
        {
            Debug.Log("Meta Quest 2 detected! Setting render scale to 0.9");
            SetRenderScale(targetRenderScale);
        }
        else
        {
            Debug.Log("Not a Quest 2 device");
        }
    }

    /// <summary>
    /// Sets the render scale for VR rendering
    /// </summary>
    /// <param name="scale">The desired render scale (0.5 to 2.0 recommended)</param>
    public void SetRenderScale(float scale)
    {
        // Apply the render scale to URP
        urpAsset.renderScale = targetRenderScale; 
    }

    /// <summary>
    /// Gets the current render scale value
    /// </summary>
    public float GetCurrentRenderScale()
    {
        return targetRenderScale;
    }

    /// <summary>
    /// Resets the render scale to the default value
    /// </summary>
    public void ResetToDefault()
    {
        SetRenderScale(defaultRenderScale);
    }

    /// <summary>
    /// Increases the render scale by a small increment
    /// </summary>
    public void IncreaseRenderScale()
    {
        SetRenderScale(targetRenderScale + 0.1f);
    }

    /// <summary>
    /// Decreases the render scale by a small increment
    /// </summary>
    public void DecreaseRenderScale()
    {
        SetRenderScale(targetRenderScale - 0.1f);
    }
}
