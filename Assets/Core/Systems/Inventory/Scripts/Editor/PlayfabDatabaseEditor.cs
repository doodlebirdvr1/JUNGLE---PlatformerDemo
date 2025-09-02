using Characters;
using Inventories;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace PlayerServices
{
    [CustomEditor(typeof(ItemDatabase))]
    public class PlayfabDatabaseEditor : Editor
    {
        public const string AUTO_SETUP_BUTTON_NAME = "auto-setup";

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            ItemDatabase playfabDatabase = (ItemDatabase)target;

            if (GUILayout.Button(nameof(playfabDatabase.Validate)))
            {
                playfabDatabase.Validate();
            }

            if (GUILayout.Button(AUTO_SETUP_BUTTON_NAME))
            {
                //only function i foudn that could asset data by type
                string[] guids = AssetDatabase.FindAssets("t:" + typeof(ScriptableObject));
                playfabDatabase._items.Clear();

                foreach (string guid in guids)
                {
                    ScriptableObject scriptableObject = AssetDatabase.LoadAssetAtPath<ScriptableObject>(AssetDatabase.GUIDToAssetPath(guid));

                    if (scriptableObject is IInventoryItem playfabItem)
                    {
                        if (string.IsNullOrEmpty(playfabItem.id))
                        {
                            Debug.LogError($"{scriptableObject.name} has no id");
                        }

                        playfabDatabase._items.Add(scriptableObject);
                    }
                }

                EditorUtility.SetDirty(playfabDatabase);
            }
        }
    }
}