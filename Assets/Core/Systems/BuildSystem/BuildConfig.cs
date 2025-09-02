using UnityEngine;

namespace Core.Systems.BuildSystem
{
    [CreateAssetMenu(fileName = "BuildConfig", menuName = "Config/Build Config")]
    public class BuildConfig : ScriptableObject
    {
        [Header("Build Type")]
        [Tooltip("Whether this is a store build")]
        public bool isStoreBuild = false;

        [Tooltip("Whether this is a local development build")]
        public bool isLocalBuild = false;

        private bool previousStoreBuild;
        private bool previousLocalBuild;

        private void OnValidate()
        {
            if (isStoreBuild != previousStoreBuild)
            {
                if (isStoreBuild)
                {
                    isLocalBuild = false;
                }
                previousStoreBuild = isStoreBuild;
            }

            if (isLocalBuild != previousLocalBuild)
            {
                if (isLocalBuild)
                {
                    isStoreBuild = false;
                }
                previousLocalBuild = isLocalBuild;
            }

            if (isLocalBuild && isStoreBuild)
            {
                isStoreBuild = true;
                isLocalBuild = false;
            }
        }
    }
}