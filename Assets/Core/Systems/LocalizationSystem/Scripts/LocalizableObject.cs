using Localization;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Localization
{
    /// <summary>
    /// part of the <see cref="Localization"/> setup, responsible for localizing <see cref="GameObject"/> using <see cref="LocalizationService"/> to update it's object content
    /// </summary>
    public class LocalizableObject : Localizable
    {
        [SerializeField]
        private List<LocalizableObjectData> _localization = new List<LocalizableObjectData>();

        public override void UpdateContent()
        {
            foreach (LocalizableObjectData localizableObjectData in _localization)
            {
                if (localizableObjectData.language == localizationService.selectedLanguage)
                {
                    localizableObjectData.gameObject.SetActive(true);
                }
                else
                {
                    localizableObjectData.gameObject.SetActive(false);
                }
            }
        }
    }
}