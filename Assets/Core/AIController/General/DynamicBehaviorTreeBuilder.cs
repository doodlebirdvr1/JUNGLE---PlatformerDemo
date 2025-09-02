using System;
using System.Collections.Generic;
using BehaviorTree;
using DamageSystem;
using UnityEngine;
using Random = UnityEngine.Random;

namespace AI
{
    public abstract class DynamicBehaviorTreeBuilder : AIBehaviorTreeBuilder
    {
        protected const string TARGET_LOCATION_KEY = "location";
        private const string WAIT_TIMER_KEY = "wait_timer";
        private const string WAYPOINT_INDEX_KEY = "waypoint_index";
        protected const string LOCOMOTION_FORCE_KEY = "forceUpdate";

        protected override void Start()
        {
            base.Start();

            if (_aiController.HasStateAuthority)
            {
                _aiController.OnDeath += AIController_OnDeath;
            }
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            if (_aiController.HasStateAuthority)
            {
                _aiController.OnDeath -= AIController_OnDeath;
            }
        }

        private void AIController_OnDeath(IDamageable damageable)
        {
            Debug.Log("AIController_OnDeath");
            root.RemoveData(TARGET_LOCATION_KEY);
            root.RemoveData(WAIT_TIMER_KEY);
            root.RemoveData(WAYPOINT_INDEX_KEY);
            root.RemoveData(LOCOMOTION_FORCE_KEY);
        }

        #region Behavior Trees

        protected Node GoToRandomPosition()
        {
            List<Node> nodes = new List<Node>
            {
                WaitForSeconds(_aiData.destinationWaitTime),
                new Leaf(nameof(CheckTargetArrival), CheckTargetArrival),
                new Leaf(nameof(FindRandomPosition), FindRandomPosition),
                new Leaf(nameof(GoToTarget), GoToTarget),
            };
            return new Sequence(nameof(GoToRandomPosition), nodes);
        }

        protected Node GoToNextWaypoint()
        {
            List<Node> nodes = new List<Node>
            {
                WaitForSeconds(_aiData.destinationWaitTime),
                new Leaf(nameof(CheckTargetArrival), CheckTargetArrival),
                new Leaf(nameof(FindNextWaypoint), FindNextWaypoint),
                new Leaf(nameof(GoToTarget), GoToTarget),
            };
            return new Sequence(nameof(GoToNextWaypoint), nodes);
        }

        #endregion

        #region Behaviors

        protected NodeState CheckTargetArrival()
        {
            if (_aiController is not DynamicAIController dynamicAIController)
            {
                Debug.LogError("CheckTargetArrival: AIController is not DynamicAIController");
                return NodeState.Failure;
            }

            if (root.GetData(TARGET_LOCATION_KEY) == null)
            {
                return NodeState.Success;
            }
            else if (!dynamicAIController.locomotion.isStopped && dynamicAIController.locomotion.HasReachedTarget())
            {
                root.RemoveData(TARGET_LOCATION_KEY);
                dynamicAIController.locomotion.Stop();
                _aiController.state = State.Idle;

                root.SetData(WAIT_TIMER_KEY, Time.time);
            }

            return NodeState.Failure;
        }

        protected NodeState GoToTarget()
        {
            if (_aiController is not DynamicAIController dynamicAIController)
            {
                Debug.LogError("GoToTarget: AIController is not DynamicAIController");
                return NodeState.Failure;
            }

            if (root.GetData(TARGET_LOCATION_KEY) is Transform targetTransform)
            {
                dynamicAIController.locomotion.GoToTarget(targetTransform);
                return NodeState.Success;
            }
            else if (root.GetData(TARGET_LOCATION_KEY) is Vector3 targetPosition)
            {
                if (dynamicAIController.locomotion.isStopped || root.GetData(LOCOMOTION_FORCE_KEY) is bool forceUpdate)
                {
                    root.RemoveData(LOCOMOTION_FORCE_KEY);
                    dynamicAIController.locomotion.GoToTarget(targetPosition);
                }

                return NodeState.Running;
            }
            else
            {
                return NodeState.Failure;
            }
        }

        protected NodeState FindRandomPosition()
        {
            if (root.GetData(TARGET_LOCATION_KEY) != null)
                return NodeState.Success;

            Vector3 randomDestination = transform.position + Random.insideUnitSphere * 10f;
            randomDestination.y = transform.position.y;
            root.SetData(TARGET_LOCATION_KEY, randomDestination);

            _aiController.state = State.Walking;
            return NodeState.Success;
        }

        protected NodeState FindNextWaypoint()
        {
            if (root.GetData(TARGET_LOCATION_KEY) != null)
                return NodeState.Success;

            if (_aiController is not DynamicAIController dynamicAIController)
            {
                Debug.LogError("FindNextWaypoint: AIController is not DynamicAIController");
                return NodeState.Failure;
            }

            if (dynamicAIController.waypoints.Count == 0)
            {
                Debug.LogError("FindNextWaypoint: No waypoints defined");
            }
            else
            {
                Vector3 nextWaypointPosition = GetNextWaypointPosition();
                root.SetData(TARGET_LOCATION_KEY, nextWaypointPosition);

                _aiController.state = State.Walking;
            }

            return NodeState.Success;
        }

        protected NodeState StopIfPlayersNearby()
        {
            if (_aiController is not DynamicAIController dynamicAIController)
            {
                Debug.LogError("StopIfPlayersNearby: AIController is not DynamicAIController");
                return NodeState.Failure;
            }

            if (_aiController.HasPlayersClose)
            {
                dynamicAIController.locomotion.Stop();
                root.RemoveData(TARGET_LOCATION_KEY);
                _aiController.state = State.Idle;
                return NodeState.Success;
            }

            return NodeState.Failure;
        }

        protected Node WaitForSeconds(float seconds)
        {
            return new Leaf($"WaitFor_{seconds}_Seconds", () =>
            {
                if (root.GetData(WAIT_TIMER_KEY) == null)
                    return NodeState.Success;

                var delta = Time.time - (float)root.GetData(WAIT_TIMER_KEY);
                if (delta >= seconds)
                {
                    root.RemoveData(WAIT_TIMER_KEY);
                    return NodeState.Success;
                }
                else
                {
                    return NodeState.Failure;
                }
            });
        }

        protected NodeState HandleStagger()
        {
            if (_aiController is not DynamicAIController dynamicAIController)
            {
                Debug.LogError("HandleStagger: AIController is not DynamicAIController");
                return NodeState.Failure;
            }

            if (!dynamicAIController.isStaggered)
                return NodeState.Failure;

            if (dynamicAIController.locomotion.IsGrounded() &&
                Time.time - dynamicAIController.staggerStartTime >= _aiData.staggerTime)
            {
                dynamicAIController.Unstagger();
                return NodeState.Success;
            }

            return NodeState.Running;
        }

        #endregion

        #region Helpers

        private Vector3 GetNextWaypointPosition()
        {
            DynamicAIController controller = (DynamicAIController)_aiController;

            int currentIndex = root.GetData(WAYPOINT_INDEX_KEY) is int index ? index : 0;
            if (currentIndex >= controller.waypoints.Count)
            {
                currentIndex = 0;
            }

            Vector3 waypointPosition = controller.waypoints[currentIndex].position;
            root.SetData(WAYPOINT_INDEX_KEY, currentIndex + 1);
            return waypointPosition;
        }

        #endregion
    }
}
