using Fusion;
using UnityEngine;
using Interactions;
using DG.Tweening;
using Teleportation;

namespace Property
{
    public class DoorController : NetworkBehaviour, IInteractable
    {
        public enum DoorState
        {
            Closed,
            Open,
            Transitioning
        }

        [SerializeField] private PropertyController _propertyController;
        [SerializeField] private float _outsideOpenAngle = -90f;
        [SerializeField] private float _insideOpenAngle = 90f;
        [SerializeField] private float _openDuration = 1f;
        [SerializeField] private Ease _openEase = Ease.OutSine;
        [SerializeField] private Ease _closeEase = Ease.InSine;

        [SerializeField] private AudioClip _doorOpenFailSound, _openDoorSound, _closeDoorSound;


        private Quaternion _closedRotation;
        private Quaternion _currentOpenRotation;
        [Networked]
        private DoorState _doorState { get; set; }
        private Tween _doorTween;
        private Vector3 _doorForward;

        private float _interactionDelay = .5f;
        private float _nextInteractionTime;
        private void Awake()
        {
            _closedRotation = transform.localRotation;
            _currentOpenRotation = _closedRotation;
            _doorForward = transform.forward;

        }

        public void TryOpenDoor(GameObject playerObj)
        {
            if (_doorState == DoorState.Transitioning)
                return;

            Transform playerPos = playerObj.GetComponent<Grabber>().playerController.transform;

            Vector3 doorToPlayer = (playerPos.position - transform.position).normalized;
            float dot = Vector3.Dot(_doorForward, doorToPlayer);

            bool isOutside = dot < 0f;
            bool isOwner = _propertyController.IsOwner(Runner.LocalPlayer);

            if (!isOutside || (isOutside && isOwner))
            {

                RPC_OpenDoor(isOutside);
            }
            else
            {
                RPC_OpenFail();
            }
        }
        [Rpc(RpcSources.All, RpcTargets.All)]

        private void RPC_OpenFail()
        {
            SFXPlayer.Instance.Play3D(_doorOpenFailSound, transform.position);
        }

        [Rpc(RpcSources.All, RpcTargets.All)]
        private void RPC_OpenDoor(bool isOutside)
        {
            if (_doorState != DoorState.Closed)
                return;
            SFXPlayer.Instance.Play3D(_openDoorSound, transform.position);

            if (!HasStateAuthority) return;
            float angle = isOutside ? _outsideOpenAngle : _insideOpenAngle;
            _currentOpenRotation = Quaternion.Euler(0, angle, 0) * _closedRotation;

            _doorTween?.Kill();
            _doorState = DoorState.Transitioning;

            _doorTween = transform.DOLocalRotateQuaternion(_currentOpenRotation, _openDuration)
                .SetEase(_openEase)
                .OnComplete(() => _doorState = DoorState.Open);
        }


        [Rpc(RpcSources.All, RpcTargets.All)]
        public void RPC_CloseDoor()
        {
            if (_doorState != DoorState.Open)
                return;
            SFXPlayer.Instance.Play3D(_closeDoorSound, transform.position);

            if (!HasStateAuthority) return;
            _doorTween?.Kill();
            _doorState = DoorState.Transitioning;

            _doorTween = transform.DOLocalRotateQuaternion(_closedRotation, _openDuration)
                .SetEase(_closeEase)
                .OnComplete(() =>
                {
                    _doorState = DoorState.Closed;
                });
        }

        public void Interact(GameObject obj)
        {
            if (_nextInteractionTime > Time.time) return;
            _nextInteractionTime = Time.time + _interactionDelay;


            if (_doorState == DoorState.Closed)
            {
                TryOpenDoor(obj);
            }
            else if (_doorState == DoorState.Open)
            {
                RPC_CloseDoor();
            }
        }

        public bool IsValid()
        {
            return _doorState != DoorState.Transitioning && _propertyController.state == PropertyState.Owned;
        }

        public void ForceOpen()
        {
            if (_doorState == DoorState.Closed)
                RPC_OpenDoor(true);
        }
        public void ForceClose()
        {
            if (_doorState == DoorState.Open)
            {
                RPC_CloseDoor();
            }
        }


    }
}
