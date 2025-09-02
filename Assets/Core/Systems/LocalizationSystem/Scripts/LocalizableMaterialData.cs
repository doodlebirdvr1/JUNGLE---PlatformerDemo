using Localization;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Localization
{
    /// <summary>
    /// part of the <see cref="Localization"/> setup, serves as dictionary for <see cref="LocalizableMaterial"/> to link <see cref="LanguageID"/> and <see cref="Material"/>
    /// </summary>
    [Serializable]
    public class LocalizableMaterialData
    {
        public LanguageID language;
        public Material material;
    }
}