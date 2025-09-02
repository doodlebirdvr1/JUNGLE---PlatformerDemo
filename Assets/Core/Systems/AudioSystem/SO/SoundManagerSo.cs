using UnityEngine;
using UnityEngine.Serialization;

namespace Core.Systems.AudioSystem
{
    [CreateAssetMenu(fileName = "SoundManagerSo", menuName = "Sound/SoundManagerSo")]
    public class SoundManagerSo : ScriptableObject
    {
        [Header("Cosmetic Audio Feedback")]
        public AudioClip purchaseSuccessSfx;
        public AudioClip purchaseFailSfx;
        public AudioClip alreadyOwnedSfx;

        
    }
}
