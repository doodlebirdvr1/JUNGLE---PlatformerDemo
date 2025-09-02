#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System;
using System.Reflection;

public class ComponentCopier : MonoBehaviour
{
    [MenuItem("Tools/Copy Components From Selected")]
    static void CopyComponents()
    {
        GameObject[] selected = Selection.gameObjects;

        if (selected.Length != 2)
        {
            Debug.LogError("Select exactly 2 GameObjects: first source, then target.");
            return;
        }

        GameObject source = selected[0];
        GameObject target = selected[1];

        foreach (Component sourceComp in source.GetComponents<Component>())
        {
            if (sourceComp is Transform) 
                continue;

            Type type = sourceComp.GetType();
            Component targetComp = target.AddComponent(type);

            foreach (FieldInfo field in type.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
            {
                if (field.IsDefined(typeof(SerializeField), true) || field.IsPublic)
                {
                    field.SetValue(targetComp, field.GetValue(sourceComp));
                }
            }
        }

        Debug.Log("Components copied from " + source.name + " to " + target.name);
    }
}
#endif