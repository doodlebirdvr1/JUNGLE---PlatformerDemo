using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Core.Systems.OculusServices;
using Core.Systems;

namespace Core.Systems.SceneManagement
{
    public class SceneManagerService : MonoBehaviour, IService
    {

        [SerializeField] private string initialSceneName = "InitializeScene";
        [SerializeField] private string gameSceneName = "GameScene";

        [Header("Loading Screen")]
        [SerializeField] private GameObject loadingScreenPrefab;
        [SerializeField] private float minimumLoadingTime = 1f;

        private GameObject currentLoadingScreen;
        private bool isLoading;
        private string currentSceneName;
        private string nextSceneName;

        public event Action<string> OnSceneLoadStarted;
        public event Action<string> OnSceneLoadCompleted;
        public event Action<float> OnLoadingProgressUpdated;

        private void Awake()
        {
            Initialize();
        }

        public void Initialize()
        {
            currentSceneName = SceneManager.GetActiveScene().name;
            GameServiceManager.RegisterService<SceneManagerService>(this);
        }

        public void Cleanup()
        {
            OnSceneLoadStarted = null;
            OnSceneLoadCompleted = null;
            OnLoadingProgressUpdated = null;

            if (currentLoadingScreen != null)
            {
                Destroy(currentLoadingScreen);
                currentLoadingScreen = null;
            }
        }

        public void LoadInitialScene()
        {
            LoadScene(initialSceneName);
        }

        public void LoadGameScene()
        {
            LoadScene(gameSceneName);
        }

        public void LoadScene(string sceneName)
        {
            if (isLoading || sceneName == currentSceneName)
                return;

            nextSceneName = sceneName;
            StartCoroutine(LoadSceneAsync(sceneName));
        }

        private IEnumerator LoadSceneAsync(string sceneName)
        {
            isLoading = true;
            OnSceneLoadStarted?.Invoke(sceneName);

            // Show loading screen
            if (loadingScreenPrefab != null)
            {
                currentLoadingScreen = Instantiate(loadingScreenPrefab);
                DontDestroyOnLoad(currentLoadingScreen);
            }

            float startTime = Time.time;

            // Start loading the scene
            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
            asyncLoad.allowSceneActivation = false;

            // Wait until the scene is fully loaded
            while (asyncLoad.progress < 0.9f)
            {
                OnLoadingProgressUpdated?.Invoke(asyncLoad.progress);
                yield return null;
            }

            // Ensure minimum loading time
            float elapsedTime = Time.time - startTime;
            if (elapsedTime < minimumLoadingTime)
            {
                yield return new WaitForSeconds(minimumLoadingTime - elapsedTime);
            }

            // Activate the scene
            asyncLoad.allowSceneActivation = true;
            yield return new WaitUntil(() => asyncLoad.isDone);

            // Update current scene
            currentSceneName = sceneName;
            isLoading = false;

            // Clean up loading screen
            if (currentLoadingScreen != null)
            {
                Destroy(currentLoadingScreen);
                currentLoadingScreen = null;
            }

            OnSceneLoadCompleted?.Invoke(sceneName);
        }

        public void ReloadCurrentScene()
        {
            LoadScene(currentSceneName);
        }

        public string GetCurrentSceneName()
        {
            return currentSceneName;
        }

        public bool IsLoading()
        {
            return isLoading;
        }

        private void OnDestroy()
        {
            Cleanup();
            GameServiceManager.UnregisterService<SceneManagerService>(this);
        }
    }
}