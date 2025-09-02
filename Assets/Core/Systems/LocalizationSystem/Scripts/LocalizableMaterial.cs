
using System.Collections.Generic;
using UnityEngine;

namespace Localization
{
    /// <summary>
    /// part of the <see cref="Localization"/> setup, responsible for localizing <see cref="GameObject"/> using <see cref="LocalizationService"/> to update it's <seealso cref="Material"/>
    /// </summary>
    public class LocalizableMaterial : Localizable
    {
        [SerializeField]
        private Renderer _localizableRenderer;
        [SerializeField]
        private List<LocalizableMaterialData> _localization = new List<LocalizableMaterialData>();

        public override void UpdateContent()
        {
            LocalizableMaterialData materialData = _localization.Find(data => data.language == localizationService.selectedLanguage);
            if (materialData != null)
            {
                _localizableRenderer.material = materialData.material;
            }
        }
    }
}