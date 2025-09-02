using AI;
using Characters;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AI
{
    public class StateEffectHandler : MonoBehaviour
    {
        [SerializeField]
        private AIController _controller;
        [SerializeField]
        private List<StateEffectPair> _stateEffectPair = new List<StateEffectPair>();
     
        // Start is called before the first frame update
        void Start()
        {
            _controller.OnStateChanged += Controller_OnStateChanged;
        }

        private void OnDestroy()
        {
            _controller.OnStateChanged -= Controller_OnStateChanged;
        }

        private void Controller_OnStateChanged(State state)
        {
            StateEffectPair stateEffectPair = _stateEffectPair.Find(effect => effect.State == state);
         
            if (stateEffectPair != null)
            {
                stateEffectPair.effect.Initialize();
            }
        }
    }
}