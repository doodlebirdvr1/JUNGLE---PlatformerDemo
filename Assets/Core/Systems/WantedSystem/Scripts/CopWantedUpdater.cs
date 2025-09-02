using DamageSystem;
using PlayerServices.Players;
using UnityEngine;

namespace WantedSystem
{
    public class CopWantedUpdater : MonoBehaviour
    {
        [SerializeField]
        private int meterChange;
        private PlayerControllable _playerControllable = null;

        public void UpdatePlayerPursuit(Character character)
        {
            if (character is PlayerControllable playerControllable && playerControllable != _playerControllable)
            {
                ClearPlayerPursuit();
                _playerControllable = playerControllable;
                _playerControllable.UpdateWantedValue(meterChange);
            }
        }

        public void ClearPlayerPursuit()
        {
            if (_playerControllable != null)
            {
                _playerControllable.UpdateWantedValue(-meterChange);
                _playerControllable = null;
            }
        }

        public void ClearPlayerPursuitDelayed()
        {
            if (_playerControllable != null)
            {
                _playerControllable.UpdateMeterInSeconds(-meterChange, 5f);
            }
        }
    }
}