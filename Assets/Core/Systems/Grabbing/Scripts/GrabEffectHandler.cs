using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Interactions
{
    public class GrabEffectHandler : MonoBehaviour
    {
        [SerializeField]
        private Grabber _grabber;


        [SerializeField]
        AudioSource _audioSource;
     
        // Start is called before the first frame update
        void Start()
        {
            _grabber.OnGrabbed += OnGrabbed;
            _grabber.OnReleased += OnReleased;
        }

        private void OnDestroy()
        {
            _grabber.OnGrabbed -= OnGrabbed;
            _grabber.OnReleased -= OnReleased;
        }

        /// <summary>
        /// callbacks related to grabbing
        /// </summary>
        private void OnGrabbed(IGrabbable grabbable)
        {
            _audioSource.Play();
        }

        /// <summary>
        /// callback for ungrabbing objects
        /// </summary>
        private void OnReleased(IGrabbable grabbable)
        {
            _audioSource.Play();

        }
    }
}
