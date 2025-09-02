using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Localization
{
    /// <summary>
    /// part of the <see cref="Localization"/> setup, abstract class implementing <see cref="ILocalizable"/> meant to detect and subsribe to <see cref="LocalizationService"/>
    /// </summary>
    public abstract class Localizable : MonoBehaviour, ILocalizable
    {
        protected LocalizationService localizationService;

        public virtual void Start()
        {
            Register();
        }

        public virtual void OnDestroy()
        {
            Unregister();
        }

        public void Register()
        {
            if (GameServiceManager.TryGetService(out localizationService, OnServiceFound))
            {
                OnServiceFound(localizationService);
            }
        }

        public void Unregister()
        {
            if (localizationService != null)
            {
                localizationService.OnLanguageChanged -= UpdateContent;
            }
        }

        public abstract void UpdateContent();


        protected void OnServiceFound(IService service)
        {
            if (service is LocalizationService localizationService)
            {
                this.localizationService = localizationService;
                this.localizationService.OnLanguageChanged += UpdateContent;
                UpdateContent();
            }
        }
    }
}