using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Localization
{
    public interface ILocalizationService :  IService
    {
        public LanguageID selectedLanguage { get; }

        public string GetLocalizedText(string id);
    }
}