using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class TransformExtensions 
{/// <summary>
/// Do given action for all child objects. It can be used for child of a child object as recursive.
/// </summary>
/// <param name="transform"></param>
/// <param name="action"></param>
/// <param name="doRecursive">Invokes child of the child object as recursive</param>
    public static void DoToAllChilds(this Transform transform, Action<Transform> action , bool doRecursive = false)
    {
        for (int i = 0; i < transform.childCount; i++) 
        {
            Transform child = transform.GetChild(i);
            if (doRecursive && child.childCount >0 )
            {
                DoToAllChilds(child,action);
            }
            action(child);
        }
    }
    /// <summary>
    /// Destroys all child objects of the transform
    /// </summary>
    /// <param name="transform"></param>
    public static void DestroyAllChilds(this Transform transform)
    {
        if (transform.childCount < 0) return;
        foreach (Transform item in transform)
        {
            UnityEngine.Object.Destroy(item.gameObject);
        }
    }
}
