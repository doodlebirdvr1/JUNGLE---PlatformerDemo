using System.Collections.Generic;

namespace BehaviorTree
{
    /// <summary>
    /// a <see cref="Node"/> meant to succeed only if all it's children succeeded, generally used to run a sequence of actions in order
    /// </summary>
    public class Sequence : Node
    {
        public Sequence(string nodeName) : base(nodeName) { }
        public Sequence(string nodeName, List<Node> children) : base(nodeName, children) { }

        public override NodeState Evaluate()
        {
            bool anyChildIsRunning = false;

            foreach (Node node in children)
            {
                switch (node.Evaluate())
                {
                    case NodeState.Failure:
                        state = NodeState.Failure;
                        return state;
                    case NodeState.Success:
                        continue;
                    case NodeState.Running:
                        anyChildIsRunning = true;
                        continue;
                    default:
                        state = NodeState.Success;
                        return state;
                }
            }

            if (anyChildIsRunning)
                state = NodeState.Running;
            else
                state = NodeState.Success;
            return state;
        }

    }

}