using UnityEngine;
using PlayerServices;
using Tools;
using NaughtyAttributes;

public class CameraFaderTest : MonoBehaviour
{
    [Header("Test Settings")]
    [SerializeField] private float testDimPercentage = 0.2f;
    [SerializeField] private float testDuration = 0.3f;

    private CameraFader fader;

    private void Start()
    {
        // Get the fader service
        if (GameServiceManager.TryGetService(out CameraFader cameraFader))
        {
            fader = cameraFader;
        }
    }


    [Button]
    // Test fade to dim
    public void TestFadeToDim()
    {
        if (fader != null)
        {
            fader.FadeToPercentage(testDimPercentage, testDuration);
        }
    }

    [Button]

    // Test fade to black
    public void TestFadeToBlack()
    {
        if (fader != null)
        {
            fader.FadeOutCamera(testDuration);
        }
    }

    // Test fade in
    public void TestFadeIn()
    {
        if (fader != null)
        {
            fader.FadeInCamera(testDuration);
        }
    }
} 