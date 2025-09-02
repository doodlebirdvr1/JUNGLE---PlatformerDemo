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
    public class SellerBehaviorTreeBuilder : AIBehaviorTreeBuilder
    {
        protected override void BuildMainTree()
        {
            List<Node> rootChildren = new List<Node>
            {
            };

            root = new Selector("Root", rootChildren);
        }
    }
}