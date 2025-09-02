using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BehaviorTree.Debugging;

namespace BehaviorTree
{
    /// <summary>
    /// Base note class meant to be extended and be evaluated for decision making as part of a <see cref="BehaviorTree"/> setup
    /// </summary>
    public class Node
    {
        public Node parent;
        public string name;

        protected NodeState state;
        protected List<Node> children = new List<Node>();

        private Dictionary<string, object> data = new Dictionary<string, object>();

        public Node(string nodeName)
        {
            parent = null;
            name = nodeName;
        }

        public Node(string nodeName, List<Node> children)
        {
            name = nodeName;

            for (int i = 0; i < children.Count; i++)
                SetChild(children[i]);
        }

        private void SetChild(Node node)
        {
            node.parent = this;
            children.Add(node);
        }

        public virtual NodeState Evaluate()
        {
            return NodeState.Failure;
        }

        public void SetData(string key, object value)
        {
            data[key] = value;
        }

        public object GetData(string key)
        {
            object value = null;

            if (data.TryGetValue(key, out value))
            {
                return value;
            }

            Node node = parent;

            while (node != null)
            {
                value = node.GetData(key);

                if (value != null)
                {
                    return value;
                }

                node = node.parent;
            }

            return null;
        }

        public bool RemoveData(string key)
        {
            if (data.ContainsKey(key))
            {
                data.Remove(key);
                return true;
            }

            Node node = parent;

            while (node != null)
            {
                bool cleared = node.RemoveData(key);

                if (cleared)
                {
                    return true;
                }

                node = node.parent;
            }

            return false;
        }

        public void PrintTree()
        {
            string tree = "";
            Stack<NodeLevel> nodeStack = new Stack<NodeLevel>();
            Node current = this;
            nodeStack.Push(new NodeLevel { level = 0, node = current });

            while (nodeStack.Count != 0)
            {
                NodeLevel nextNode = nodeStack.Pop();
                tree += new string('-', nextNode.level) + nextNode.node.name + "=> " + nextNode.node.state + "\n";

                for (int i = nextNode.node.children.Count - 1; i >= 0; i--)
                {
                    nodeStack.Push(new NodeLevel { level = nextNode.level + 1, node = nextNode.node.children[i] });
                }
            }

            Debug.Log(tree);
        }
    }
}