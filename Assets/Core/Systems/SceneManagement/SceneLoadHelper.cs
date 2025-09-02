using UnityEngine;
using UnityEngine.SceneManagement;
using Cysharp.Threading.Tasks;
using Tools.SessionManagement;

namespace Core.Systems.SceneManagement
{
    public class SceneLoadHelper : MonoBehaviour
    {
        private static SceneLoadHelper instance;
        [SerializeField]
        private SessionConfig _sessionConfig;
        [SerializeField]
        private string _loadingScene = "LoadingScene";

        public static SceneLoadHelper Instance
        {
            get
            {
                if (instance == null)
                {
                    GameObject go = new GameObject("SceneLoadHelper");
                    instance = go.AddComponent<SceneLoadHelper>();
                }
                return instance;
            }
        }

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public async UniTask LoadSceneAsync(string sceneName)
        {
            var operation = SceneManager.LoadSceneAsync(sceneName);
            while (!operation.isDone)
            {
                await UniTask.Yield();
            }
        }

        public async UniTask ReLoadGameScene()
        {
            // First load the loading scene
            await LoadSceneAsync(_loadingScene);
            
            // Then load the game scene
            await LoadSceneAsync(_sessionConfig.sceneName);
        }
    }
} 