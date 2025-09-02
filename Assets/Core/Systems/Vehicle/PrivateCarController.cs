using Fusion;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
namespace Vehicle
{
    public class PrivateCarController : CarController
    {
        [Networked, OnChangedRender(nameof(OnPlayerNameChanged))]
        private string _playerName { get; set; }

        [SerializeField]
        private List<TMP_Text> _playerNameTexts;

        public CarDamageHandler CarDamageHandler;

        public event Action OnCarSetOnFire;
        public override void Spawned()
        {
            base.Spawned();
            if (_playerName != null)
            {
                OnPlayerNameChanged();
            }
        }
        public override bool IsValid()
        {
            return base.IsValid() && HasStateAuthority;
        }

        public void SetPlayerName(string playerName)
        {
            _playerName = playerName;
        }

        private void OnPlayerNameChanged()
        {
            foreach (TMP_Text text in _playerNameTexts)
            {
                text.text = _playerName;
            }
        }
        public override void SetCarOnFire()
        {
            base.SetCarOnFire();
            CarHealthSaveManager.Save(_carType, 0);
            OnCarSetOnFire?.Invoke();
        }
    }
}