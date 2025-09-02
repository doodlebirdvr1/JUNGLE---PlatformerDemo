using Core.Locomotion;
using Interactions;
using PlayerServices.Players;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Vehicle
{
    public class Driver : MonoBehaviour, IRider
    {
        [SerializeField]
        private CarInteractableSphereDetector _leftDetector, _rightDetector;
        //[SerializeField]
        //private HybridLocomotion _hybridLocomotion;
        [SerializeField]
        private PlayerController _playerController;

        private bool _isTeased;


        private InputAction _exitCarAction, _steerAction, _throttleAction, _reverseAction,
        _leftInteractAction, _rightInteractAction;


        private Player _player;
        private Transform _playerTransform, _playerParent, _playerCamera, _playerTurnParent;
        private CarController _car;

        private VehicleInputActions _vehicleInputActions;


        private GameSettingsService _gameSettingsService;
        private void Start()
        {
            _vehicleInputActions = new VehicleInputActions();
            _exitCarAction = _vehicleInputActions.DriverActionMap.ExitCarAction;
            _leftInteractAction = _vehicleInputActions.DriverActionMap.LeftInteractAction;
            _rightInteractAction = _vehicleInputActions.DriverActionMap.RightIntereaction;

            _steerAction = _vehicleInputActions.CarActionMap.SteerAction;
            _throttleAction = _vehicleInputActions.CarActionMap.ThrottleAction;
            _reverseAction = _vehicleInputActions.CarActionMap.ReverseAction;

            EnableDriverInput();

            _exitCarAction.performed += Exit;
            _leftInteractAction.performed += DetectLeft;
            _rightInteractAction.performed += DetectRight;


            _player = _playerController.locomotion;
            _playerTransform = _player.transform;
            _playerParent = _playerTransform.parent;
            _playerTurnParent = _playerTransform.GetChild(0);
            _playerCamera = _playerTurnParent.GetChild(0);

            GameServiceManager.TryGetService(out _gameSettingsService, OnServiceFound);

            _playerController.OnPlayerCaught += PlayerCaught;
            _playerController.OnPlayerReleased += PlayerReleased;
        }
        private void OnServiceFound(IService service)
        {
            if (service != null && service is GameSettingsService)
            {
                _gameSettingsService = service as GameSettingsService;
            }
        }

        private void OnDisable()
        {
            _exitCarAction.performed -= Exit;
            _leftInteractAction.performed -= DetectLeft;
            _rightInteractAction.performed -= DetectRight;

            _playerController.OnPlayerCaught -= PlayerCaught;
            _playerController.OnPlayerReleased -= PlayerReleased;

            DisableDriverInput();

            DisableCarInput();

            if (_car != null)
            {
                _car.OnchangeStatAuthority -= OnCarStatAuthorityChange;
            }
        }
        public void Ride(CarController car)
        {
            car.OnchangeStatAuthority += OnCarStatAuthorityChange;

            car.RequestToDrive();

        }
        public void OnCarStatAuthorityChange(CarController car)
        {
            car.OnchangeStatAuthority -= OnCarStatAuthorityChange;
            if (!car.HasStateAuthority) return;

            _car = car;
            _car.SetDriver(this);
            EnterCar();
        }
        private void EnterCar()
        {


            IgnoreCollisionBetweenObjects(_playerTransform, _car.transform, true);
            _playerController.locomotion.DisableGorillaMovement(true);
            _playerController.locomotion.enabled = false;
            _gameSettingsService.DisableHybridLocomotion();

            _playerTransform.GetComponent<Rigidbody>().isKinematic = true;
            _playerTransform.GetComponent<Rigidbody>().interpolation = RigidbodyInterpolation.None;

            _playerTransform.parent = _car.GetSeat();
            _playerTransform.position = _car.GetSeat().position;


            Vector3 cameraDirection = _car.GetSeat().forward;
            cameraDirection.Normalize();

            Quaternion cameraTargetRotation = Quaternion.LookRotation(cameraDirection, _car.GetSeat().up);

            float cameraYaw = _playerCamera.localRotation.eulerAngles.y;
            Quaternion cameraYawOnly = Quaternion.Euler(0, cameraYaw, 0);

            Quaternion requiredTurnParentRotation = cameraTargetRotation * Quaternion.Inverse(cameraYawOnly);

            _playerTurnParent.rotation = requiredTurnParentRotation;


            Vector3 requiredTurnParentPosition = _car.GetSeat().position - (_playerTurnParent.rotation * _playerCamera.localPosition);

            _playerTurnParent.position = requiredTurnParentPosition;




            EnableCarInput();



        }

        public void ExitCar()
        {
            if (_car == null) return;
            DisableCarInput();


            _playerTransform.gameObject.SetActive(false);

            _playerTransform.transform.eulerAngles = Vector3.zero;
            Vector3 euler = _playerTurnParent.rotation.eulerAngles;
            _playerTurnParent.rotation = Quaternion.Euler(0f, euler.y, 0f);

            _playerTransform.gameObject.SetActive(true);

            _playerTransform.parent = _playerParent;
            _playerTransform.GetComponent<Rigidbody>().isKinematic = false;
            _playerTransform.GetComponent<Rigidbody>().interpolation = RigidbodyInterpolation.Interpolate;

            _playerController.teleportationHandler.Teleport(_car.GetExitPos());
            IgnoreCollisionBetweenObjects(_playerTransform, _car.transform, false);
            _gameSettingsService.EnableHybridLocomotion();
            _playerController.locomotion.enabled = true;
            _playerController.locomotion.DisableGorillaMovement(false);

            _car.ExitCar();
            _car = null;

            EnableDriverInput();

        }


        private void Exit(InputAction.CallbackContext callback)
        {
            if (_car != null)
            {
                ExitCar();
                return;
            }

        }
        private void DetectLeft(InputAction.CallbackContext callback)
        {
            if (_leftDetector.TryDetect(out CarController car))
                car.Interact(gameObject);
        }
        private void DetectRight(InputAction.CallbackContext callback)
        {
            if (_rightDetector.TryDetect(out CarController car))
                car.Interact(gameObject);
        }
        private void EnableCarInput()
        {
            _steerAction.Enable();
            _throttleAction.Enable();
            _reverseAction.Enable();

            _rightInteractAction.Disable();
            _leftInteractAction.Disable();
        }
        private void DisableCarInput()
        {
            _steerAction.Disable();
            _throttleAction.Disable();
            _reverseAction.Disable();

        }
        private void EnableDriverInput()
        {
            _rightInteractAction.Enable();
            _leftInteractAction.Enable();
            _exitCarAction.Enable();
        }

        private void DisableDriverInput()
        {
            _rightInteractAction.Disable();
            _leftInteractAction.Disable();
            _exitCarAction.Disable();
        }
        public void Update()
        {
            if (_car == null) return;
            float steer = _steerAction.ReadValue<float>();
            bool isThrottle = _throttleAction.IsPressed();
            bool isReverse = _reverseAction.IsPressed();

            if (!_isTeased)
                _car.SetInput(steer, isThrottle, isReverse);
        }

        private void SetAllCollidersEnabled(Transform root, bool enabled)
        {
            Collider[] colliders = root.GetComponentsInChildren<Collider>(includeInactive: true);

            foreach (var col in colliders)
            {
                col.enabled = enabled;
            }
        }
        void IgnoreCollisionBetweenObjects(Transform rootA, Transform rootB, bool ignore)
        {
            Collider[] collidersA = rootA.GetComponentsInChildren<Collider>();
            Collider[] collidersB = rootB.GetComponentsInChildren<Collider>();

            foreach (Collider colliderA in collidersA)
            {
                foreach (Collider colliderB in collidersB)
                {
                    Physics.IgnoreCollision(colliderA, colliderB, ignore);
                }
            }
        }

        public void Tease()
        {
            _isTeased = true;
        }

        public void Untease()
        {
            _isTeased = false;
        }

        private void PlayerCaught()
        {
            ExitCar();
            DisableDriverInput();
        }

        private void PlayerReleased()
        {
            EnableDriverInput();
        }
    }
}
