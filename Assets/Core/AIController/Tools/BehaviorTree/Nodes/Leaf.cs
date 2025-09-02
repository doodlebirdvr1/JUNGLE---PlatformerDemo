using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
namespace BehaviorTree
{
    /// <summary>
    /// a <see cref="Node"/> meant to execute a certain behavior
    /// </summary>
    public class Leaf : Node
    {
       private Func<NodeState> evaluate;
      
        public Leaf(string nodeName, Func<NodeState> evaluationFunc) : base(nodeName)
        {
            evaluate = evaluationFunc;
        }

        public Leaf(string nodeName, List<Node> children, Func<NodeState> evaluationFunc) : base(nodeName, children)
        {
            evaluate = evaluationFunc;
        }

        public override NodeState Evaluate()
        {
            if (evaluate == null)
            {
                return NodeState.Failure;
            }

            return evaluate();
        }
    }
}