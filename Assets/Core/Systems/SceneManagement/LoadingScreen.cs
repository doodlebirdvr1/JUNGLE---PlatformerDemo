using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Core.Systems.SceneManagement;

namespace Core.Systems.SceneManagement
{
    public class LoadingScreen : MonoBehaviour
    {
        [SerializeField] private Slider progressBar;
        [SerializeField] private TextMeshProUGUI progressText;
        [SerializeField] private TextMeshProUGUI loadingText;
        [SerializeField] private float progressBarSpeed = 5f;

        private float currentProgress;
        private float targetProgress;

        private void OnEnable()
        {
            // if (SceneManagerService.Instance != null)
            // {
            //     SceneManagerService.Instance.OnLoadingProgressUpdated += UpdateProgress;
            // }
        }

        private void OnDisable()
        {
            // if (SceneManagerService.Instance != null)
            // {
            //     SceneManagerService.Instance.OnLoadingProgressUpdated -= UpdateProgress;
            // }
        }

        private void Update()
        {
            // Smoothly update the progress bar
            if (currentProgress != targetProgress)
            {
                currentProgress = Mathf.MoveTowards(currentProgress, targetProgress, progressBarSpeed * Time.deltaTime);
                UpdateUI();
            }
        }

        private void UpdateProgress(float progress)
        {
            targetProgress = progress;
        }

        private void UpdateUI()
        {
            if (progressBar != null)
            {
                progressBar.value = currentProgress;
            }

            if (progressText != null)
            {
                progressText.text = $"{Mathf.Round(currentProgress * 100)}%";
            }
        }
    }
} 