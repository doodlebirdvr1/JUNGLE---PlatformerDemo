using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Core.Systems.BuildSystem;

public class BuildHelper : EditorWindow
{
    private string buildPath = "Builds";
    private string buildName = "GTA-VR";
    private BuildTarget buildTarget = BuildTarget.StandaloneWindows64;
    private BuildOptions buildOptions = BuildOptions.None;
    private bool developmentBuild = false;
    private bool autoRunBuild = false;
    private bool showAdvancedOptions = false;
    private string[] scenes;
    private Vector2 scrollPosition;
    private List<string> selectedScenes = new List<string>();

    // Build Configuration
    private BuildConfig buildConfig;
    private string packageName = "com.squidostudio.projectalpha";
    private const string DEBUG_PACKAGE_SUFFIX = "_debug";

    // Version Settings
    private string bundleVersion = "1.0.0";
    private int bundleVersionCode = 1;
    private bool autoIncrementVersionCode = true;

    private bool lastStoreBuild = false;
    private bool lastLocalBuild = false;
    private string lastPackageName = "";

    [MenuItem("Tools/Build Helper")]
    public static void ShowWindow()
    {
        GetWindow<BuildHelper>("Build Helper");
    }

    private void OnEnable()
    {
        // Get all scenes in the project
        scenes = EditorBuildSettings.scenes
            .Where(scene => scene.enabled)
            .Select(scene => scene.path)
            .ToArray();

        // Select all scenes by default
        selectedScenes.Clear();
        selectedScenes.AddRange(scenes);

        // Load existing BuildConfig
        buildConfig = AssetDatabase.LoadAssetAtPath<BuildConfig>("Assets/Core/Systems/BuildSystem/BuildConfig.asset");
        if (buildConfig == null)
        {
            Debug.LogError("BuildConfig asset not found at Assets/Core/Systems/BuildSystem/BuildConfig.asset");
            return;
        }

        // Initialize last states
        lastStoreBuild = buildConfig.isStoreBuild;
        lastLocalBuild = buildConfig.isLocalBuild;
        lastPackageName = packageName;

        // Load current version settings
        bundleVersion = PlayerSettings.bundleVersion;
        bundleVersionCode = PlayerSettings.Android.bundleVersionCode;

        // Subscribe to editor update
        EditorApplication.update += OnEditorUpdate;
    }

    private void OnDisable()
    {
        // Unsubscribe from editor update
        EditorApplication.update -= OnEditorUpdate;
    }

    private void OnEditorUpdate()
    {
        // Check if any build settings have changed
        if (lastStoreBuild != buildConfig.isStoreBuild || lastLocalBuild != buildConfig.isLocalBuild || lastPackageName != packageName)
        {
            string newPackageName = packageName;

            if (buildConfig.isStoreBuild)
            {
                newPackageName = "com.squidostudio.projectalpha";
            }
            else if (buildConfig.isLocalBuild)
            {
                newPackageName = "com.squidostudio.projectalpha" + DEBUG_PACKAGE_SUFFIX;
            }

            if (newPackageName != lastPackageName)
            {
                Debug.Log($"Immediately updating package name to: {newPackageName}");
                SetPackageName(newPackageName);
            }

            // Update last states
            lastStoreBuild = buildConfig.isStoreBuild;
            lastLocalBuild = buildConfig.isLocalBuild;
            lastPackageName = newPackageName;
        }
    }

    private void OnGUI()
    {
        scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("Build Configuration", EditorStyles.boldLabel);

        // Build Type Selection using BuildConfig
        EditorGUI.BeginChangeCheck();
        bool newStoreBuild = EditorGUILayout.Toggle("Store Build", buildConfig.isStoreBuild);
        if (EditorGUI.EndChangeCheck())
        {
            buildConfig.isStoreBuild = newStoreBuild;
            EditorUtility.SetDirty(buildConfig);
            AssetDatabase.SaveAssets();
        }

        EditorGUI.BeginChangeCheck();
        bool newLocalBuild = EditorGUILayout.Toggle("Local Build", buildConfig.isLocalBuild);
        if (EditorGUI.EndChangeCheck())
        {
            buildConfig.isLocalBuild = newLocalBuild;
            EditorUtility.SetDirty(buildConfig);
            AssetDatabase.SaveAssets();
        }

        // Show current build type and package name
        EditorGUILayout.Space(5);
        EditorGUILayout.LabelField("Current Build Type: " + (buildConfig.isLocalBuild ? "Local Build" : (buildConfig.isStoreBuild ? "Store Build" : "Custom")), EditorStyles.boldLabel);
        EditorGUILayout.LabelField("Current Package Name: " + packageName);

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("Build Settings", EditorStyles.boldLabel);

        // Basic Settings
        buildPath = EditorGUILayout.TextField("Build Path", buildPath);
        buildName = EditorGUILayout.TextField("Build Name", buildName);
        buildTarget = (BuildTarget)EditorGUILayout.EnumPopup("Build Target", buildTarget);

        // Package Name and Version Settings (for Android/iOS)
        if (buildTarget == BuildTarget.Android || buildTarget == BuildTarget.iOS)
        {
            EditorGUILayout.Space(5);
            EditorGUILayout.LabelField("Version Settings", EditorStyles.boldLabel);

            EditorGUI.BeginDisabledGroup(buildConfig.isLocalBuild || buildConfig.isStoreBuild);
            string newPackageName = EditorGUILayout.TextField("Package Name", packageName);
            if (newPackageName != packageName)
            {
                packageName = newPackageName;
                Debug.Log("Package name manually changed to: " + packageName);
            }
            EditorGUI.EndDisabledGroup();

            // Version settings
            EditorGUI.BeginChangeCheck();
            string newBundleVersion = EditorGUILayout.TextField("Bundle Version", bundleVersion);
            if (EditorGUI.EndChangeCheck())
            {
                bundleVersion = newBundleVersion;
                PlayerSettings.bundleVersion = bundleVersion;
                Debug.Log("Bundle version updated to: " + bundleVersion);
            }

            EditorGUI.BeginChangeCheck();
            int newBundleVersionCode = EditorGUILayout.IntField("Bundle Version Code", bundleVersionCode);
            if (EditorGUI.EndChangeCheck())
            {
                bundleVersionCode = newBundleVersionCode;
                PlayerSettings.Android.bundleVersionCode = bundleVersionCode;
                Debug.Log("Bundle version code updated to: " + bundleVersionCode);
            }

            autoIncrementVersionCode = EditorGUILayout.Toggle("Auto Increment Version Code", autoIncrementVersionCode);
        }

        developmentBuild = EditorGUILayout.Toggle("Development Build", developmentBuild);
        autoRunBuild = EditorGUILayout.Toggle("Auto Run After Build", autoRunBuild);

        EditorGUILayout.Space(10);
        showAdvancedOptions = EditorGUILayout.Foldout(showAdvancedOptions, "Advanced Options");
        if (showAdvancedOptions)
        {
            EditorGUI.indentLevel++;
            buildOptions = (BuildOptions)EditorGUILayout.EnumFlagsField("Build Options", buildOptions);
            EditorGUI.indentLevel--;
        }

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("Scenes to Build", EditorStyles.boldLabel);
        
        // Scene Selection
        EditorGUI.indentLevel++;
        foreach (string scene in scenes)
        {
            bool isSelected = selectedScenes.Contains(scene);
            bool newSelected = EditorGUILayout.Toggle(Path.GetFileNameWithoutExtension(scene), isSelected);
            
            if (newSelected != isSelected)
            {
                if (newSelected)
                    selectedScenes.Add(scene);
                else
                    selectedScenes.Remove(scene);
            }
        }
        EditorGUI.indentLevel--;

        EditorGUILayout.Space(20);

        // Build Buttons
        EditorGUILayout.BeginHorizontal();
        
        if (GUILayout.Button("Build", GUILayout.Height(30)))
        {
            BuildGame(false);
        }

        if (GUILayout.Button("Build and Run", GUILayout.Height(30)))
        {
            BuildGame(true);
        }

        EditorGUILayout.EndHorizontal();

        EditorGUILayout.EndScrollView();
    }

    private void BuildGame(bool runAfterBuild)
    {
        if (selectedScenes.Count == 0)
        {
            EditorUtility.DisplayDialog("Build Error", "Please select at least one scene to build.", "OK");
            return;
        }

        // Create build path if it doesn't exist
        if (!Directory.Exists(buildPath))
        {
            Directory.CreateDirectory(buildPath);
        }

        // Set build options
        BuildOptions options = buildOptions;
        if (developmentBuild)
        {
            options |= BuildOptions.Development;
        }

        string finalPackageName;
        // Apply build configuration
        if (buildConfig.isLocalBuild)
        {
            options |= BuildOptions.Development;
            finalPackageName = "com.squidostudio.projectalpha" + DEBUG_PACKAGE_SUFFIX;
            Debug.Log("Building as Local Build with package: " + finalPackageName);
        }
        else if (buildConfig.isStoreBuild)
        {
            options &= ~BuildOptions.Development;
            finalPackageName = "com.squidostudio.projectalpha";
            Debug.Log("Building as Store Build with package: " + finalPackageName);
        }
        else
        {
            finalPackageName = packageName;
            Debug.Log("Building with custom package: " + finalPackageName);
        }

        // Switch to the correct build target first
        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        
        // Set the package name
        SetPackageName(finalPackageName);

        // Set build path
        string path = Path.Combine(buildPath, buildName);
        if (buildTarget == BuildTarget.StandaloneWindows64)
        {
            path += ".exe";
        }

        // Build the game
        BuildPipeline.BuildPlayer(selectedScenes.ToArray(), path, buildTarget, options);

        // Run the build if requested
        if (runAfterBuild || autoRunBuild)
        {
            System.Diagnostics.Process.Start(path);
        }
    }

    private void SetPackageName(string packageName)
    {
        // Switch to Android target first
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
        {
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        }

        // Set package name based on build target
        switch (buildTarget)
        {
            case BuildTarget.Android:
                PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, packageName);
                if (autoIncrementVersionCode)
                {
                    PlayerSettings.Android.bundleVersionCode = PlayerSettings.Android.bundleVersionCode + 1;
                    bundleVersionCode = PlayerSettings.Android.bundleVersionCode;
                    Debug.Log($"Auto-incremented bundle version code to: {bundleVersionCode}");
                }
                Debug.Log($"Setting Android application identifier to: {packageName}");
                break;
            case BuildTarget.iOS:
                PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.iOS, packageName);
                Debug.Log($"Setting iOS application identifier to: {packageName}");
                break;
            case BuildTarget.StandaloneWindows:
            case BuildTarget.StandaloneWindows64:
                PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Standalone, packageName);
                Debug.Log($"Setting Standalone application identifier to: {packageName}");
                break;
        }

        // Force Unity to save the changes
        EditorApplication.ExecuteMenuItem("File/Save Project");
        AssetDatabase.SaveAssets();
    }
}