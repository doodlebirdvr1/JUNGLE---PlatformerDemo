using UnityEngine;
using System.Collections.Generic;

namespace Tools.Admin.UI
{
    public class AdminPanel : MonoBehaviour
    {
        [SerializeField]
        private AdminSpawnLookup _adminSpawnLookup;
        [SerializeField]
        private AdminSpawnType _adminSpawnType;
        [SerializeField]
        private Transform _container;
        [SerializeField]
        private AdminButton _buttonPrefab;
        private List<AdminButton> buttons = new List<AdminButton>();

        private void OnEnable()
        {
            RefreshPanel();
        }

        private void RefreshPanel()
        {
            ClearButtons();
            GenerateButtons();
        }

        private void GenerateButtons()
        {
            AdminSpawnGroup group = _adminSpawnLookup.spawnGroups.Find(i => i.type == _adminSpawnType);
            if (group == null)
            {
                return;
            }

            foreach (AdminSpawnData adminSpawnData in group.spawnData)
            {
                AdminButton button = Instantiate(_buttonPrefab,_container);
                button.Initialize(adminSpawnData.id);
                buttons.Add(button);
            }
        }

        private void ClearButtons()
        {
            foreach (AdminButton button in buttons)
            {
                Destroy(button.gameObject);
            }

            buttons.Clear();
        }
    }
}