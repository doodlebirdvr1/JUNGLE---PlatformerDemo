using Characters;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Characters
{
    [CreateAssetMenu(fileName = nameof(CharacterData), menuName = nameof(Characters) + "/" + nameof(CharacterData))]
    public class CharacterData : ScriptableObject
    {
        [Tooltip("Character base stats")]
        public float maxHealth;
        [Tooltip("Character faction, allow identification of hostile characters")]
        public Faction faction;

        public float hitCooldown = 2f;
    }
}