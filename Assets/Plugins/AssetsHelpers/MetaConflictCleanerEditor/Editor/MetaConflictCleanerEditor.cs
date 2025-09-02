using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class MetaConflictCleanerEditor : EditorWindow
{
    private static readonly List<string> conflictedFiles = new();

    [MenuItem("Tools/Repair/Scan & Clean .meta Files with Git Conflicts")]
    private static void ScanAndCleanConflictedMetaFiles()
    {
        conflictedFiles.Clear();
        string projectRoot = Application.dataPath.Substring(0, Application.dataPath.LastIndexOf("/Assets"));
        string[] metaFiles = Directory.GetFiles(projectRoot, "*.meta", SearchOption.AllDirectories);

        foreach (var file in metaFiles)
        {
            if (ContainsGitConflict(file))
            {
                conflictedFiles.Add(file);
            }
        }

        if (conflictedFiles.Count == 0)
        {
            EditorUtility.DisplayDialog("Scan Complete", "No .meta files with merge conflicts were found.", "OK");
            return;
        }

        // Step 1: Show the list
        string list = string.Join("\n", conflictedFiles.ConvertAll(Path.GetFileName));
        bool confirm = EditorUtility.DisplayDialog(
            "Conflicted .meta Files Found",
            $"The following {conflictedFiles.Count} .meta files contain Git conflict markers:\n\n{list}\n\nDo you want to delete them?",
            "Yes, Delete Them",
            "Cancel"
        );

        // Step 2: Ask for confirmation
        if (confirm)
        {
            int deletedCount = 0;
            foreach (string file in conflictedFiles)
            {
                try
                {
                    File.Delete(file);
                    Debug.LogWarning($"Deleted conflicted .meta file: {file}");
                    deletedCount++;
                }
                catch (System.Exception ex)
                {
                    Debug.LogError($"Failed to delete {file}: {ex.Message}");
                }
            }

            // Step 3: Final confirmation
            AssetDatabase.Refresh();
            EditorUtility.DisplayDialog(
                "Cleanup Complete",
                $"Deleted {deletedCount} .meta file(s) with conflicts.\nCheck the console for details.",
                "OK"
            );
        }
        else
        {
            Debug.Log("Meta conflict cleanup canceled by user.");
        }
    }

    private static bool ContainsGitConflict(string path)
    {
        try
        {
            string content = File.ReadAllText(path);
            return content.Contains("<<<<<<<< HEAD");
        }
        catch
        {
            return false;
        }
    }
}