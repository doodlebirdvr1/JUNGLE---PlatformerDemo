using BehaviorTree;
using System.Collections.Generic;
using DamageSystem;
using UnityEngine;

namespace AI
{
    public class CopBehaviorTreeBuilder : DynamicBehaviorTreeBuilder
    {
        public const string TARGET_CHARACTER_KEY = "character";

        private float _lineOfSight;

        protected override void BuildMainTree()
        {
            _lineOfSight = _aiData.lineOfSight;

            List<Node> nodes = new List<Node>
            {
                new Leaf(nameof(HandleStagger), HandleStagger),
                InteractWithHostileTarget(),
                InteractWithSupportRequests(),
                GoToNextWaypoint()
            };

            root = new Selector("Root", nodes);
        }

        protected Node InteractWithHostileTarget()
        {
            Node findHostileTarget = new Leaf(nameof(FindHostileTarget), FindHostileTarget);

            List<Node> nodes = new List<Node>
            {
                findHostileTarget,
                ReactToHostileTarget(),
            };

            return new Sequence(nameof(InteractWithHostileTarget), nodes);
        }

        protected Node ReactToHostileTarget()
        {
            List<Node> nodes = new List<Node>
            {
                FightHostileTarget(),
                new Leaf(nameof(GoToTarget), GoToTarget)
            };

            return new Selector("ReactToHostileTarget", nodes);
        }

        protected Node FightHostileTarget()
        {
            List<Node> children = new List<Node>
            {
                new Leaf(nameof(Shoot), Shoot),
                new Leaf(nameof(CheckLineOfSight), CheckLineOfSight),
                new Leaf(nameof(Catch), Catch),
                new Leaf(nameof(CheckTargetArrival), CheckTargetArrival),
            };

            return new Sequence(nameof(FightHostileTarget), children);
        }

        protected Node InteractWithSupportRequests()
        {
            List<Node> children = new List<Node>
            {
                new Leaf(nameof(CheckSupportRequests), CheckSupportRequests),
                new Leaf(nameof(GoToTarget), GoToTarget),
                new Leaf(nameof(CheckTargetArrival), CheckTargetArrival),
            };

            return new Sequence(nameof(InteractWithSupportRequests), children);
        }

        protected NodeState CheckSupportRequests()
        {
            if (_aiController is not CopAIController)
            {
                Debug.LogError("CheckSupportRequests: AIController is not a CopAIController");
                return NodeState.Failure;
            }

            if (_dataProcessingCenter.TryGetSupportRequests(out Vector3 location))
            {
                root.SetData(TARGET_LOCATION_KEY, location);
                root.SetData(LOCOMOTION_FORCE_KEY, true);
                _aiController.state = State.Walking;
                return NodeState.Success;
            }

            return NodeState.Failure;
        }

        protected NodeState CheckLineOfSight()
        {
            if (_aiController is not CopAIController copAIController)
            {
                Debug.LogError("CheckLineOfSight: AIController is not a CopAIController");
                return NodeState.Failure;
            }

            Character character = root.GetData(TARGET_CHARACTER_KEY) as Character;

            if (!copAIController.mainWeapon.isReady)
                return NodeState.Running;

            if (character != null && HasLineOfSight(character.transform.position, _aiData.maxAimAngle, _lineOfSight))
            {
                copAIController.locomotion.Stop();
                return NodeState.Success;
            }

            return NodeState.Failure;
        }

        protected NodeState Shoot()
        {
            if (_aiController is not CopAIController copAIController)
            {
                Debug.LogError("Shoot: AIController is not a CopAIController");
                return NodeState.Failure;
            }

            return copAIController.secondaryWeapon.TryTriggerActivation() ? NodeState.Success : NodeState.Running;
        }

        protected NodeState Catch()
        {
            if (_aiController is not CopAIController copAIController)
            {
                Debug.LogError("Catch: AIController is not a CopAIController");
                return NodeState.Failure;
            }

            if (copAIController.mainWeapon.TryTriggerActivation())
            {
                _aiController.state = State.Catching;
                root.RemoveData(TARGET_LOCATION_KEY);
                root.RemoveData(TARGET_CHARACTER_KEY);
                return NodeState.Success;
            }

            if (!copAIController.mainWeapon.isReady)
            {
                _aiController.state = State.Catching;
                return NodeState.Running;
            }

            return NodeState.Failure;
        }

        protected NodeState FindHostileTarget()
        {
            if (_aiController is not CopAIController copAIController)
            {
                Debug.LogError("FindHostileTarget: AIController is not a CopAIController");
                return NodeState.Failure;
            }

            if (!copAIController.mainWeapon.isReady)
            {
                _aiController.state = State.Catching;
                return NodeState.Running;
            }

            if (_dataProcessingCenter.TryGetHostileTarget(out Character character))
            {
                root.SetData(TARGET_CHARACTER_KEY, character);
                root.SetData(TARGET_LOCATION_KEY, character.transform);

                _aiController.state = State.Chasing;
                copAIController.awarenessUpdater.UpdateAwarenessState(Awareness.AwarenessState.Alerted);
                copAIController.copWantedUpdater.UpdatePlayerPursuit(character);
                return NodeState.Success;
            }

            copAIController.awarenessUpdater.UpdateAwarenessState(Awareness.AwarenessState.Neutral);
            copAIController.copWantedUpdater.ClearPlayerPursuit();
            root.RemoveData(TARGET_CHARACTER_KEY);
            return NodeState.Failure;
        }

        protected bool HasLineOfSight(Vector3 targetPosition, float maxAngle, float range)
        {
            Vector3 difference = targetPosition - transform.position;
            float angle = Vector3.Angle(difference, transform.forward);

            return angle <= maxAngle && difference.magnitude <= range;
        }
    }
}
