using Fusion;
using UnityEngine;
using Core.Shared;

namespace Core.Networking
{
    [RequireComponent(typeof(NetworkTransform))]
    [DefaultExecutionOrder(NetworkHand.EXECUTION_ORDER)]
    public class NetworkHand : NetworkBehaviour
    {
        public const int EXECUTION_ORDER = NetworkRig.EXECUTION_ORDER + 10;
        [SerializeField] private NetworkTransform _networkTransform;
        public HandRepresenter handRepresenter;
        [SerializeField] private RigPart _side;
        [SerializeField] private Transform _ikReference;

        [Networked] public HandCommand HandCommand { get; set; }

        public bool IsLocalNetworkRig => _rig.IsLocalNetworkRig;
        public HardwareHand LocalHardwareHand => IsLocalNetworkRig ? (Side == RigPart.LeftController ? _rig.hardwareRig.leftHand : _rig.hardwareRig.rightHand) : null;
        public RigPart Side => _side;
        public Transform IkReference => _ikReference;

        private NetworkRig _rig;
        private ChangeDetector _changeDetector;
        public bool disableTracking = false;
        public Vector3 inputPosition = Vector3.zero;

        private void Awake()
        {
            _rig = GetComponentInParent<NetworkRig>();
            _networkTransform = GetComponent<NetworkTransform>();
        }

        public override void Spawned()
        {
            base.Spawned();
            _changeDetector = GetChangeDetector(ChangeDetector.Source.SnapshotFrom);
        }

        public override void Render()
        {
            base.Render();
            if (IsLocalNetworkRig)
            {
                // Extrapolate for local user : we want to have the visual at the good position as soon as possible, so we force the visuals to follow the most fresh hand pose
                UpdateRepresentationWithLocalHardwareState();
            }
            else
            {
                foreach (var changedNetworkedVarName in _changeDetector.DetectChanges(this))
                {
                    if (changedNetworkedVarName == nameof(HandCommand))
                    {
                        // Will be called when the local user change the hand pose structure
                        // We trigger here the actual animation update
                        UpdateHandRepresentationWithNetworkState();
                    }
                }
            }
        }

        // Update the hand representation each time the network structure HandCommand is updated
        void UpdateHandRepresentationWithNetworkState()
        {
            if (handRepresenter != null) handRepresenter.SetHandCommand(HandCommand);
        }

        // Update the hand representation with local hardware HandCommand
        void UpdateRepresentationWithLocalHardwareState()
        {
            if (_rig.hardwareRig == null) return;
            if (handRepresenter != null) handRepresenter.SetHandCommand(LocalHardwareHand.handCommand);
        }

        public void ApplyChange(Vector3 position, Quaternion rotation)
        {
            if (!disableTracking)
            {
                transform.localPosition = position;
                transform.rotation = rotation;
            }

            inputPosition = position;
        }
    }
}
