using Characters;
using Fusion;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AI
{
    /// <summary>
    /// temporary class to visualize damage
    /// </summary>
    public class AIEffectHandler : NetworkBehaviour
    {
        [SerializeField]
        private AIController _controller;

        public override void Spawned()
        {
            base.Spawned();
        }

        public override void Despawned(NetworkRunner runner, bool hasState)
        {
            _controller.OnStateChanged -= OnStateChanged;
            base.Despawned(runner, hasState);

        }
        private void OnStateChanged(State state)
        {
            switch (state)
            {
                case State.Catching:
                    {
                        break;
                    }

                case State.Idle:
                    {
                        break;
                    }
            }
        }
    }
}