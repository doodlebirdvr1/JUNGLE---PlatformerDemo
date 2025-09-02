using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Localization
{
    [CreateAssetMenu(fileName = nameof(LocalizationData), menuName = nameof(Localization) + "/" + nameof(LocalizationData))]
    public class LocalizationData : ScriptableObject
    {
        public TextAsset locaizationAsset;
    }
}