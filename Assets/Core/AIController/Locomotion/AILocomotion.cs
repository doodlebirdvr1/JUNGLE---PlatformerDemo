using System.Collections;
using AI;
using System.Collections.Generic;
using Tools;
using UnityEngine;
using UnityEngine.AI;

namespace Locomotion
{
    /// <summary>
    /// base class used by <see cref="AIController"/> for locomotion
    /// </summary>
    public class AILocomotion : MonoBehaviour
    {
        [SerializeField]
        private Rigidbody _rigidbody;
        [SerializeField]
        private NavMeshAgent _agent;
        [SerializeField]
        private int _amountOfPotentialPositions = 2;
        [SerializeField]
        private MovementSettings _settings;
        [SerializeField]
        private Transform _visuals;
        [SerializeField]
        private float _angularSpeed = 9999f;
        
        [SerializeField, Tooltip("Length of the ground detection ray")]
        private float _groundRayLength = 1.5f;
        [SerializeField]
        private LayerMask groundLayerMask;
        
        private Vector3 _targetPosition = Vector3.zero;
        private Transform _target;
        private Quaternion _rotation;
        private float _stoppingDistance;
        private List<Vector3> _potentialPositions;
        
        public bool isStopped
        {
            get
            {
                if (IsOnNavMesh())
                    return _agent.isStopped;
                else
                    return true;
            }
        }

        public void UpdateSettings(float stoppingDistance)
        {
            _agent.speed = _settings.maxSpeed;
            _agent.acceleration = _settings.sharpness;
            _stoppingDistance = stoppingDistance;
            _agent.stoppingDistance = stoppingDistance;
            _agent.angularSpeed = _angularSpeed;
        }
        public void UpdateSettings(MovementSettings settings)
        {
            _settings = settings;
            _agent.speed = settings.maxSpeed;
            _agent.acceleration = settings.sharpness;
            _agent.angularSpeed = _angularSpeed;
        }

        public void GoToTarget(Transform target)
        {
            SetIsStopped(false);
            _targetPosition = Vector3.zero;
            _target = target;

            Shapes.GenerateCircle(target.position, _stoppingDistance / 2, _amountOfPotentialPositions, out _potentialPositions);

            if (_potentialPositions.Count > 0)
            {
                _targetPosition = _potentialPositions[Random.Range(0, _potentialPositions.Count)];
                if (NavMesh.SamplePosition(_targetPosition, out NavMeshHit hit, 1f, NavMesh.AllAreas))
                {
                    _targetPosition = hit.position;
                    _agent.SetDestination(_targetPosition);
                }
            }
        }

        public void GoToTarget(Vector3 destination)
        {
            SetIsStopped(false);
            _target = null;
            _targetPosition = destination;

            if (!IsOnNavMesh())
                return;
            
            if (NavMesh.SamplePosition(_targetPosition, out NavMeshHit hit, 1f, NavMesh.AllAreas))
            {
                _targetPosition = hit.position;
                _agent.SetDestination(_targetPosition);
            }
        }

        public void Start()
        {
            SetIsStopped(false);
        }

        public void Stop()
        {
            SetIsStopped(true);
        }

        private void SetIsStopped(bool stopped)
        {
            if(IsOnNavMesh())
                _agent.isStopped = stopped;
        }
        
        public void Stagger()
        {
            _rigidbody.isKinematic = false;
            _agent.updatePosition = false;
            EnableAgentRotation(false);
            Stop();
        }
        
        public void Unstagger()
        {
            _rigidbody.isKinematic = true;
            _rigidbody.linearVelocity = Vector3.zero;
            if (IsOnNavMesh())
            {
                _agent.Warp(transform.position);
                _agent.updatePosition = true;
            }
    
            EnableAgentRotation(true);
            Start();
        }

        /// <summary>
        /// Enable or disable NavMeshAgent rotation. Disabling allows for manual visuals rotation.
        /// </summary>
        private void EnableAgentRotation(bool enable)
        {
            _agent.updateRotation = enable;
        }
        
        public bool IsGrounded()
        {
            return Physics.Raycast(transform.position, Vector3.down, _groundRayLength, groundLayerMask);
        }

        public void ClearTarget()
        {
            Stop();
            _target = null;
        }

        public bool HasReachedTarget()
        {
            if (IsOnNavMesh())
            {
                return !_agent.pathPending && _agent.remainingDistance <= _stoppingDistance;
            }
            else
            {
                return false;
            }
        }

        private void OnDrawGizmos()
        {
            // Define the ray origin and direction
            Vector3 rayOrigin = transform.position + Vector3.up * 0.1f;
            Vector3 rayDirection = Vector3.down * _groundRayLength;

            // Determine grounded state using the same raycast as in IsGrounded()
            bool isTouchingGround = Physics.Raycast(rayOrigin, Vector3.down, _groundRayLength, groundLayerMask);

            // Set gizmo color based on grounded state
            Gizmos.color = isTouchingGround ? Color.green : Color.red;

            // Draw the ray and a small sphere at the ray end
            Gizmos.DrawLine(rayOrigin, rayOrigin + rayDirection);
            Gizmos.DrawSphere(rayOrigin + rayDirection, 0.02f);
        }

        public void Warp(Vector3 position, bool fromRevive = false)
        {
            if (!fromRevive)
            {
                Stop();
                if(IsOnNavMesh())
                    _agent.ResetPath();
            }
            
            EnableAgentRotation(true);
            _rigidbody.linearVelocity = Vector3.zero;
            StartCoroutine(WarpRoutine(position));
        }

        private IEnumerator WarpRoutine(Vector3 position)
        {
            _agent.enabled = false;

            if (NavMesh.SamplePosition(position, out NavMeshHit hit, 2f, NavMesh.AllAreas))
            {
                transform.position = hit.position;
                _agent.nextPosition = hit.position;
            }

            yield return null;

            _agent.enabled = true;
            _agent.Warp(transform.position);
            _agent.updatePosition = true;
            _agent.ResetPath();
        }

        public void OnDeath()
        {
            _agent.updatePosition = false;
            EnableAgentRotation(false);
            Stop();
            _agent.enabled = false;
        }

        private bool IsOnNavMesh()
        {
            return _agent.enabled && NavMesh.SamplePosition(_agent.transform.position, out _, 1f, NavMesh.AllAreas);
        }
    }
}