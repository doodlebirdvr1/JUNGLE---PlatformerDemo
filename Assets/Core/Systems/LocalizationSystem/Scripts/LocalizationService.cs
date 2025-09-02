using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Localization
{
    /// <summary>
    /// Service responsible for parsing storing and delvierying localization data along with detecting the selected language
    /// </summary>
    public class LocalizationService : MonoBehaviour, ILocalizationService
    {
        private const int LANGUAGE_CODE_ID = 0;
        private const int LOCALIZATION_KEY_ID = 0;

        [SerializeField]
        private LocalizationData _localizationData;
        [field: SerializeField]
        public LanguageID selectedLanguage { get; private set; } = LanguageID.EN;
        private Dictionary<LanguageID, Dictionary<string, string>> _languages = new Dictionary<LanguageID, Dictionary<string, string>>();
        [SerializeField]
        private bool _autoDetectLanguage = true;

        public delegate void LanguageChangeHandler();
        public LanguageChangeHandler OnLanguageChanged;

        private void Awake()
        {
            Initialize();
            GameServiceManager.RegisterService(this);
        }

        private void OnDestroy()
        {
            GameServiceManager.UnregisterService(this);
        }

        public void Initialize()
        {
            if (_autoDetectLanguage)
            {
                UpdateSelectedLanguage();
            }

            ReadData();
        }

        private void UpdateSelectedLanguage()
        {
            switch (Application.systemLanguage)
            {
                case SystemLanguage.French:
                    {
                        selectedLanguage = LanguageID.FR;
                        break;
                    }

                default:
                    {
                        selectedLanguage = LanguageID.EN;
                        break;
                    }
            }
        }

        public string GetLocalizedText(string id)
        {
            if (!string.IsNullOrEmpty(id) && _languages.TryGetValue(selectedLanguage, out Dictionary<string, string> selectedLocalization) && selectedLocalization.TryGetValue(id, out string localizedText))
            {
                return localizedText;
            }

            return id;
        }

        //Might need to move to another thread if thread freezes
        private void ReadData()
        {
            string original = _localizationData.locaizationAsset.text;
            string[] rows = original.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);

            //initial row containing language codes
            string[] languageCodes = rows[LANGUAGE_CODE_ID].Split(",");
            foreach (string language in languageCodes)
            {
                if (Enum.TryParse(language, out LanguageID languageID))
                {
                    _languages.Add(languageID, new Dictionary<string, string>());
                }
            }

            for (int i = 1; i < rows.Length; i++)
            {
                string[] localizedText = rows[i].Split(",");

                for (int j = 0; j < localizedText.Length; j++)
                {
                    Debug.Log(languageCodes[j]);
                    if (Enum.TryParse(languageCodes[j], out LanguageID languageID))
                    {
                        _languages[languageID].Add(localizedText[LOCALIZATION_KEY_ID], localizedText[j]);
                    }
                }
            }

            LogData();
        }
     
        private void LogData()
        {
            string localizationData = "";
            foreach (var languages in _languages)
            {
                localizationData += $"language: {languages.Key} \n";
                foreach (var content in languages.Value)
                {
                    localizationData += $"\t{content.Key}: {content.Value} \n";
                }
            }

            Debug.Log(localizationData);
        }
    }
}