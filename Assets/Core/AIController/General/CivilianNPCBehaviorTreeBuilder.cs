using BehaviorTree;
using System.Collections.Generic;
using UnityEngine;

namespace AI
{
    /// <summary>
    /// Base class for the decision making of AI, using along the <see cref="Node"/> and <see cref="Leaf"/> to setup a series of behavior trees for AI
    /// </summary>
    public class CivilianNPCBehaviorTreeBuilder : DynamicBehaviorTreeBuilder
    {
        protected override void BuildMainTree()
        {
            List<Node> rootChildren = new List<Node>
            {
                new Leaf(nameof(HandleCallForHelp), HandleCallForHelp),
                new Leaf(nameof(StopIfPlayersNearby), StopIfPlayersNearby),
                GoToNextWaypoint()
            };

            root = new Selector("Root", rootChildren);
        }
        
        protected NodeState HandleCallForHelp()
        {
            if (_aiController is not CivilianAIController civilianAIController)
            {
                Debug.LogError("Trying to handle CallForHelp but aiController is not CivilianAIController");
                return NodeState.Failure;
            }

            if (!civilianAIController.isStaggered)
            {
                return NodeState.Failure;
            }
            
            if (!civilianAIController.IsCallingForHelp)
            {
                civilianAIController.Unstagger();
                return NodeState.Success;
            }

            return NodeState.Running;
        }

    }
}