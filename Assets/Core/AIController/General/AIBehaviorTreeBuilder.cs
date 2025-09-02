using BehaviorTree;
using Characters;
using DamageSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AI
{
    /// <summary>
    /// Base class for the decision making of AI, using along the <see cref="Node"/> and <see cref="Leaf"/> to setup a series of behavior trees for AI
    /// </summary>
    public abstract class AIBehaviorTreeBuilder : MonoBehaviour
    {
        [SerializeField]
        protected AIController _aiController;
        [SerializeField]
        protected DataProcessingCenter _dataProcessingCenter;
        [SerializeField]
        private bool _printTree;
        protected Node root;
        private Coroutine _tickCoroutine;
        protected AIData _aiData => _aiController.characterData as AIData;

        protected virtual void Start()
        {
            
        }
        
        protected virtual void OnDestroy()
        {
            
        }
        
        /// <summary>
        /// Build the behavior trees and start the evaluation loop
        /// </summary>
        public void BuildAndRun()
        {
            //build main tree
            BuildMainTree();

            //clear in case of mistake
            if (_tickCoroutine != null)
            {
                StopCoroutine(_tickCoroutine);
            }

            //start tick
            _tickCoroutine = StartCoroutine(Tick());
        }

        protected abstract void BuildMainTree();

        /// <summary>
        /// time to run decision making:
        /// traversal of decision making tree and data refresh
        /// </summary>
        private IEnumerator Tick()
        {
            yield return null;
            while (_aiController.health > 0)
            {
                _dataProcessingCenter.RefreshData();
                root.Evaluate();
                if (_printTree)
                {
                    root.PrintTree();
                }
                yield return new WaitForSeconds(_aiData.reactionTime);
            }

            _tickCoroutine = null;
        }
    }
}