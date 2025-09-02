using Localization;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Localization
{
    /// <summary>
    /// part of the <see cref="Localization"/> setup, serves as dictionary for <see cref="LocalizableObject"/> to link <see cref="LanguageID"/> and <see cref="GameObject"/>
    /// </summary>
    [Serializable]
    public class LocalizableObjectData
    {
        public LanguageID language;
        public GameObject gameObject;
    }
}