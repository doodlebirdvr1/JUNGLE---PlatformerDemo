using UnityEngine;
using System;

namespace Core.Systems.BuildSystem
{
    public class BuildConfigService : MonoBehaviour, IService
    {
        [Header("Build Settings")]
        [SerializeField] private BuildConfig buildConfig;

        private void Awake()
        {
            if (buildConfig == null)
            {
                Debug.LogError("[BuildConfigService] BuildConfig is not assigned! Please assign a BuildConfig asset in the inspector.");
                return;
            }

            GameServiceManager.RegisterService(this);
            Debug.Log($"[BuildConfigService] Initialized with {(buildConfig.isStoreBuild ? "Store" : "Local")} build configuration");
        }

        private void OnDestroy()
        {
            GameServiceManager.UnregisterService(this);
        }

        public bool IsStoreBuild()
        {
            ValidateConfig();
            return buildConfig.isStoreBuild;
        }

        public bool IsLocalBuild()
        {
            ValidateConfig();
            return buildConfig.isLocalBuild;
        }

        private void ValidateConfig()
        {
            if (buildConfig == null)
            {
                throw new InvalidOperationException("BuildConfig is not assigned! Please assign a BuildConfig asset in the inspector.");
            }
        }
    }
} 