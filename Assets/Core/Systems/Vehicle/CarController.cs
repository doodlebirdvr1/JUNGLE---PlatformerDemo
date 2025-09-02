using Fusion;
using System.Collections.Generic;
using UnityEngine;
using Interactions;
using System;
using Fusion.Sockets;

using System.Collections;
using PlayerServices;
using PlayerServices.Players;

namespace Vehicle
{
    public abstract class CarController : NetworkBehaviour, IInteractable, IStateAuthorityChanged, INetworkRunnerCallbacks
    {
        [SerializeField] private Rigidbody _rb;
        [SerializeField] protected CarType _carType;

        public CarType CarType => _carType;


        [Header("Wheel Colliders")]
        [SerializeField] private WheelCollider _frontLeftWheelCollider;
        [SerializeField] private WheelCollider _frontRightWheelCollider;
        [SerializeField] private WheelCollider _rearLeftWheelCollider;
        [SerializeField] private WheelCollider _rearRightWheelCollider;

        [Header("Wheel Meshes")]
        [SerializeField] private Transform _frontLeftWheelMesh;
        [SerializeField] private Transform _frontRightWheelMesh;
        [SerializeField] private Transform _rearLeftWheelMesh;
        [SerializeField] private Transform _rearRightWheelMesh;

        [Header("Driving Parameters")]
        [SerializeField] private float _maxForwardSpeed = 30f;
        [SerializeField] private float _maxReverseSpeed = 10f;
        [SerializeField] private float _maxTorque = 1000f;
        [SerializeField] private float _maxReverseTorque = 500f;
        [SerializeField] private float _brakeTorque = 2000f;
        [SerializeField] private float _maxSteerAngle = 30f;
        [SerializeField] private float _steeringSpeed = 5f;
        [SerializeField] private float _decelerationSpeed = 0.5f;

        [Header("Steering Wheel")]
        [SerializeField] private float _maxSteeringWheelRotation = 120f;
        [SerializeField] private Transform _steeringWheel;

        [Header("Seat")]
        [SerializeField] private Transform _seatPosition;

        [Header("Exit Points")]
        [SerializeField] private List<Transform> _exitPositions = new List<Transform>();

        [SerializeField] private float _exitCheckRadius = 0.5f;
        [SerializeField] private LayerMask _collisionMask;

        [Header("Audio")]
        [SerializeField] private CarAudio _carAudio;
        [SerializeField] private float _maxRpmAudio;

        [Header("Bump")]
        [SerializeField] private DetectionHandler<IBumpable> _BumpableDetectionHandler;
        [SerializeField] private float _speedDistanceMultiplayer, _speedHightMultiplayer;

        [Header("Fire & explosion")]
        [SerializeField] private float _fireTriggerTime = 5;
        [SerializeField] private float _explosionDelay = 3;
        [SerializeField] private ParticleSystem _carFireParticle;
        [SerializeField] private ParticleSystem _carExplosionParicle;
        [SerializeField] private AudioClip _explosionSound;

        [Header("Damage")]
        [SerializeField] private AnimationCurve _velocityToDamage;

        [Header("Health")]
        [SerializeField] private float _healthPoint;

        public float HealthPoint => _healthPoint;


        public delegate void ChangeStatAuthorityDelegate(CarController car);
        public event ChangeStatAuthorityDelegate OnchangeStatAuthority;

        private float _currentSpeed;
        private float _currentSteerAngle;
        private float _targetSteerAngle;
        private float _speedFactor;

        [Networked, OnChangedRender(nameof(UpdateCarAudio))]
        private float _currentRpm { get; set; }

        [Networked]
        private bool _hasDriver { get; set; }
        private Driver _driver;

        public bool HasDriver => _hasDriver;

        [Networked, OnChangedRender(nameof(PlayFireParticle))]
        private bool _isOnFire { get; set; }
        [HideInInspector]
        [Networked]
        public float TimeOnExit { get; set; }

        private float _steer;
        private bool _isThrottle, _isReverse;

        private float _flippedTimer;

        private Quaternion _initialSteeringRotation;

        private PlayerService _playerService;

        private List<Vector3> _exitLocalOffsets;

        private bool _isDestroyed;

        private void Start()
        {
            _initialSteeringRotation = _steeringWheel.localRotation;
        }

        public override void Spawned()
        {

            base.Spawned();


            Runner.AddCallbacks(this);

            SetExitLocalOffsets();

            GameServiceManager.TryGetService(out _playerService, OnServiceFound);


        }




        private void SetExitLocalOffsets()
        {
            _exitLocalOffsets = new List<Vector3>();

            foreach (Transform t in _exitPositions)
            {
                _exitLocalOffsets.Add(t.localPosition);
            }
        }
        private void OnServiceFound(IService service)
        {
            _playerService = service as PlayerService;
        }
        public void Interact(GameObject obj)
        {
            if (obj.TryGetComponent<IRider>(out var rider))
            {
                rider.Ride(this);
            }
        }

        public virtual bool IsValid()
        {
            return !_hasDriver && !_isOnFire;
        }
        public void RequestToDrive()
        {
            if (_hasDriver) return;
            if (HasStateAuthority)
            {
                OnchangeStatAuthority?.Invoke(this);
                return;
            }
            Object.RequestStateAuthority();
        }
        public void SetDriver(Driver driver)
        {
            _hasDriver = true;
            _driver = driver;
        }
        public Transform GetSeat()
        {
            return _seatPosition;
        }
        public Vector3 GetExitPos()
        {
            foreach (Vector3 exitLocalOffset in _exitLocalOffsets)
            {
                Vector3 checkPos = _rb.position + _rb.rotation * exitLocalOffset;

                if (IsValidExitPosition(checkPos))
                    return checkPos;
            }

            return _rb.position + Vector3.up * 3;
        }

        private bool IsValidExitPosition(Vector3 position)
        {
            Vector3 seatPos = _seatPosition.position;

            bool isBlocked = Physics.OverlapSphere(position, _exitCheckRadius, _collisionMask, QueryTriggerInteraction.Ignore).Length > 0;

            if (isBlocked)
                return false;

            if (position.y <= 0f)
                return false;

            float distance = Vector3.Distance(seatPos, position);

            Vector3 direction = (position - seatPos).normalized;

            bool isPathClear = !Physics.Raycast(seatPos, direction, distance, _collisionMask, QueryTriggerInteraction.Ignore);

            return isPathClear;
        }
        public void SetInput(float steer, bool isThrottle, bool isReverse)
        {
            _steer = steer;
            _isThrottle = isThrottle;
            _isReverse = isReverse;
        }
        public void ExitCar()
        {
            _hasDriver = false;
            _driver = null;
            _steer = 0;
            _isThrottle = false;
            _isReverse = false;

            TimeOnExit = Runner.SimulationTime;
        }
        public override void FixedUpdateNetwork()
        {
            base.FixedUpdateNetwork();

            CheckFlipStatus();

            SetRearTorque(0);
            SetFrontTorque(0);
            ApplyBrakeTorque(0);

            Slowdown();
            _currentRpm = _rearRightWheelCollider.rpm;

            if (!_hasDriver) return;

            if (_BumpableDetectionHandler.TryDetect(out IBumpable bumpable))
            {
                OnBumpableDetectorDetect(bumpable);
            }


            _currentSpeed = Vector3.Dot(_rb.rotation * Vector3.forward, _rb.linearVelocity);

            HandleDriving();
            Steering();
            RotateSteeringWheel();
        }

        private void HandleDriving()
        {

            if (_isThrottle)
            {
                if (_currentSpeed < -1f)
                {
                    ApplyBrakeTorque(_brakeTorque);
                }
                else
                {
                    _speedFactor = Mathf.InverseLerp(0, _maxForwardSpeed, Mathf.Abs(_currentSpeed));
                    float currentMotorTorque = Mathf.Lerp(_maxTorque, 0, _speedFactor);

                    if (_currentSpeed < _maxForwardSpeed)
                    {
                        SetRearTorque(currentMotorTorque * .5f);
                        SetFrontTorque(currentMotorTorque * .5f);
                    }
                }
            }
            else if (_isReverse)
            {
                if (_currentSpeed > 1f)
                {
                    ApplyBrakeTorque(_brakeTorque);
                }
                else
                {
                    _speedFactor = Mathf.InverseLerp(0, _maxReverseSpeed, Mathf.Abs(_currentSpeed));
                    float currentMotorTorque = Mathf.Lerp(_maxReverseTorque, 0, _speedFactor);

                    if (Mathf.Abs(_currentSpeed) < _maxReverseSpeed)
                    {
                        SetRearTorque(-currentMotorTorque * .5f);
                        SetFrontTorque(-currentMotorTorque * .5f);
                    }
                }
            }
        }

        private void Steering()
        {
            _targetSteerAngle = _steer * _maxSteerAngle;

            float adjustedspeedFactor = Mathf.InverseLerp(5, _maxForwardSpeed, Mathf.Abs(_currentSpeed));
            float adjustedTurnAngle = _targetSteerAngle * (1 - adjustedspeedFactor);
            _currentSteerAngle = Mathf.Lerp(_currentSteerAngle, adjustedTurnAngle, Runner.DeltaTime * _steeringSpeed);

            _frontLeftWheelCollider.steerAngle = _currentSteerAngle;
            _frontRightWheelCollider.steerAngle = _currentSteerAngle;

            UpdateWheel(_frontLeftWheelCollider, _frontLeftWheelMesh);
            UpdateWheel(_frontRightWheelCollider, _frontRightWheelMesh);
            UpdateWheel(_rearLeftWheelCollider, _rearLeftWheelMesh);
            UpdateWheel(_rearRightWheelCollider, _rearRightWheelMesh);
        }

        private void Slowdown()
        {
            if (!_isThrottle && !_isReverse)
            {
                _rb.linearVelocity = Vector3.Lerp(_rb.linearVelocity, Vector3.zero, Runner.DeltaTime * _decelerationSpeed);
            }
            if (!_hasDriver && Mathf.Abs(_rb.linearVelocity.magnitude) > 0.1f)
            {
                UpdateWheel(_frontLeftWheelCollider, _frontLeftWheelMesh);
                UpdateWheel(_frontRightWheelCollider, _frontRightWheelMesh);
                UpdateWheel(_rearLeftWheelCollider, _rearLeftWheelMesh);
                UpdateWheel(_rearRightWheelCollider, _rearRightWheelMesh);
            }
        }

        private void SetFrontTorque(float torque)
        {
            _frontLeftWheelCollider.motorTorque = torque;
            _frontRightWheelCollider.motorTorque = torque;
        }

        private void SetRearTorque(float torque)
        {
            _rearLeftWheelCollider.motorTorque = torque;
            _rearRightWheelCollider.motorTorque = torque;
        }

        private void ApplyBrakeTorque(float torque)
        {
            _frontLeftWheelCollider.brakeTorque = torque;
            _frontRightWheelCollider.brakeTorque = torque;
            _rearLeftWheelCollider.brakeTorque = torque;
            _rearRightWheelCollider.brakeTorque = torque;
        }

        private void UpdateWheel(WheelCollider col, Transform mesh)
        {
            col.GetWorldPose(out Vector3 position, out Quaternion rotation);
            mesh.SetPositionAndRotation(position, rotation);
        }

        public void StateAuthorityChanged()
        {
            OnchangeStatAuthority?.Invoke(this);
        }


        void RotateSteeringWheel()
        {
            float t = Mathf.InverseLerp(-_maxSteerAngle, _maxSteerAngle, _currentSteerAngle);

            float rotation = Mathf.Lerp(_maxSteeringWheelRotation, -_maxSteeringWheelRotation, t);

            Quaternion steerRotation = Quaternion.AngleAxis(rotation, Vector3.forward);
            _steeringWheel.localRotation = _initialSteeringRotation * steerRotation;
        }
        private void UpdateCarAudio()
        {
            float torqueFactor = Mathf.InverseLerp(0, _maxRpmAudio, Mathf.Abs(_currentRpm));
            _carAudio.UpdateTorque(torqueFactor);
        }


        private void OnBumpableDetectorDetect(IBumpable bumpable)
        {
            float speed = _rb.linearVelocity.magnitude;
            if (speed < 3) return;
            PlayerControllable playerControllable;
            if (!_playerService.TryGetLocalPlayerControllable(out playerControllable)) return;

            Rigidbody rb = bumpable.GetRigidbody();
            if (rb != null)
            {
                Vector3 dir = rb.position - transform.position;
                dir.y = 0;
                float distance = _speedDistanceMultiplayer * speed;
                float archeight = _speedHightMultiplayer * speed;

                float minSpeed = _velocityToDamage.keys[0].time;
                float maxSpeed = _velocityToDamage.keys[_velocityToDamage.length - 1].time;

                float clampedSpeed = Mathf.Clamp(speed, minSpeed, maxSpeed);

                float damage = _velocityToDamage.Evaluate(clampedSpeed); ;
                bumpable.Bump(dir.normalized * distance, archeight, damage, playerControllable);
            }
        }
        private bool IsFlipped()
        {
            float dot = Vector3.Dot(transform.up, Vector3.up);
            return dot < 0.5f;
        }
        private bool IsOnSide()
        {
            float dot = Vector3.Dot(transform.right, Vector3.up);
            return Mathf.Abs(dot) > 0.80f;
        }
        private bool AreWheelsGrounded()
        {
            return IsWheelGrounded(_frontLeftWheelCollider) ||
                   IsWheelGrounded(_frontRightWheelCollider) ||
                   IsWheelGrounded(_rearLeftWheelCollider) ||
                   IsWheelGrounded(_rearRightWheelCollider);
        }

        private bool IsWheelGrounded(WheelCollider wheel)
        {
            return wheel.GetGroundHit(out WheelHit hit);
        }
        private void CheckFlipStatus()
        {

            if (_rb.linearVelocity.magnitude < .1f && (IsFlipped() || IsOnSide()) || !AreWheelsGrounded())
            {
                _flippedTimer += Runner.DeltaTime;
                if (_flippedTimer >= _fireTriggerTime)
                {
                    SetCarOnFire();
                }
            }
            else
            {
                _flippedTimer = 0f;
            }
        }
        private IEnumerator TriggerFire()
        {
            _isOnFire = true;
            if (_driver != null) _driver.ExitCar();
            yield return new WaitForSeconds(_explosionDelay);
            DestroyCar();
        }
        public virtual void SetCarOnFire()
        {
            if (_isOnFire) return;
            StartCoroutine(TriggerFire());

        }

        private void PlayFireParticle()
        {
            _carFireParticle.gameObject.SetActive(true);
            _carFireParticle.Play();
        }


        [Rpc(sources: RpcSources.All, targets: RpcTargets.StateAuthority)]
        public void RPC_DestroyCar()
        {
            DestroyCar();
        }

        public void DestroyCar()
        {

            if (!HasStateAuthority || _isDestroyed || Object == null || !Object.IsValid) return;
            _isDestroyed = true;
            if (_hasDriver)
            {
                _driver.ExitCar();
            }

            Runner.RemoveCallbacks(this);
            Runner.Despawn(Object);
        }


        public override void Despawned(NetworkRunner runner, bool hasState)
        {
            base.Despawned(runner, hasState);
            SFXPlayer.Instance.Play3D(_explosionSound, transform.position);
            Instantiate(_carExplosionParicle, transform.position, Quaternion.identity);

        }
        public void OnPlayerLeft(NetworkRunner runner, PlayerRef player)
        {
            if (Object == null)
            {
                return;
            }

            if (Object.StateAuthority == player)
            {

                ExitCar();
                //DestroyCar();
                //Object.ReleaseStateAuthority();
            }
        }
        #region FusionCallbacks
        public void OnObjectExitAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player)
        {
        }

        public void OnObjectEnterAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player)
        {
        }

        public void OnPlayerJoined(NetworkRunner runner, PlayerRef player)
        {
        }



        public void OnShutdown(NetworkRunner runner, ShutdownReason shutdownReason)
        {
        }

        public void OnDisconnectedFromServer(NetworkRunner runner, NetDisconnectReason reason)
        {
        }

        public void OnConnectRequest(NetworkRunner runner, NetworkRunnerCallbackArgs.ConnectRequest request, byte[] token)
        {
        }

        public void OnConnectFailed(NetworkRunner runner, NetAddress remoteAddress, NetConnectFailedReason reason)
        {
        }

        public void OnUserSimulationMessage(NetworkRunner runner, SimulationMessagePtr message)
        {
        }

        public void OnReliableDataReceived(NetworkRunner runner, PlayerRef player, ReliableKey key, ArraySegment<byte> data)
        {
        }

        public void OnReliableDataProgress(NetworkRunner runner, PlayerRef player, ReliableKey key, float progress)
        {
        }

        public void OnInput(NetworkRunner runner, NetworkInput input)
        {
        }

        public void OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input)
        {
        }

        public void OnConnectedToServer(NetworkRunner runner)
        {
        }

        public void OnSessionListUpdated(NetworkRunner runner, List<SessionInfo> sessionList)
        {
        }

        public void OnCustomAuthenticationResponse(NetworkRunner runner, Dictionary<string, object> data)
        {
        }

        public void OnHostMigration(NetworkRunner runner, HostMigrationToken hostMigrationToken)
        {
        }

        public void OnSceneLoadDone(NetworkRunner runner)
        {
        }

        public void OnSceneLoadStart(NetworkRunner runner)
        {
        }
        #endregion
    }
}