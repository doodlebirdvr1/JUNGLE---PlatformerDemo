using System.Collections.Generic;
using UnityEngine;

namespace BehaviorTree
{
    /// <summary>
    /// a <see cref="Node"/> meant to succeed if only one of it's children succeeded, generally used as a root of a sub-tree making decision by priority
    /// </summary>
    public class Selector : Node
    {
        public Selector(string nodeName) : base(nodeName) { }
        public Selector(string nodeName, List<Node> children) : base(nodeName, children) { }

        public override NodeState Evaluate()
        {
            foreach (Node node in children)
            {
                switch (node.Evaluate())
                {
                    case NodeState.Failure:
                        continue;
                    case NodeState.Success:
                        state = NodeState.Success;
                        return state;
                    case NodeState.Running:
                        state = NodeState.Running;
                        return state;
                    default:
                        continue;
                }
            }

            state = NodeState.Failure;
            return state;
        }

    }

}