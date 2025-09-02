using BehaviorTree;
using System.Collections.Generic;

namespace AI
{
    /// <summary>
    /// Base class for the decision making of AI, using along the <see cref="Node"/> and <see cref="Leaf"/> to setup a series of behavior trees for AI
    /// </summary>
    public class BuyerNPCBehaviorTreeBuilder : DynamicBehaviorTreeBuilder
    {
        protected override void BuildMainTree()
        {
            List<Node> rootChildren = new List<Node>
            {
                new Leaf(nameof(HandleStagger), HandleStagger),
                new Leaf(nameof(StopIfPlayersNearby), StopIfPlayersNearby),
                GoToNextWaypoint()
            };

            root = new Selector("Root", rootChildren);
        }
    }
}