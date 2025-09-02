using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Tools.EditorExtensions
{
    [Serializable]
    public class ScriptableObjectBrowserData
    {
        public string name;
        public List<ScriptableObject> scriptableObjects;
    }

    [CreateAssetMenu(fileName = nameof(ScriptableObjectBrowserDataContainer), menuName = nameof(Tools) + "/" + nameof(EditorExtensions) + "/" + nameof(ScriptableObjectBrowserDataContainer))]
    public class ScriptableObjectBrowserDataContainer : ScriptableObject
    {
        public List<ScriptableObjectBrowserData> data = new List<ScriptableObjectBrowserData>();
    }
}