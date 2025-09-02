using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Localization
{
    /// <summary>
    /// part of the <see cref="Localization"/> setup, responsible for localizing <see cref="TextMeshPro"/> using <see cref="LocalizationService"/> to update it's text content
    /// </summary>
    public class LocalizeTextNoneUI : Localizable
    {
        [SerializeField]
        private TextMeshPro _text;
        [SerializeField]
        [TextArea]
        private string _key;

        public override void UpdateContent()
        {
            _text.text = localizationService.GetLocalizedText(_key);
        }
    }
}