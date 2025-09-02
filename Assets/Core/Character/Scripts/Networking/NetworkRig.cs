using Core.Shared;
using Fusion;
using UnityEngine;

namespace Core.Networking
{
    [RequireComponent(typeof(NetworkTransform))]
    // We ensure to run after the NetworkTransform or NetworkRigidbody, to be able to override the interpolation target behavior in Render()
    [DefaultExecutionOrder(NetworkRig.EXECUTION_ORDER)]
    public class NetworkRig : NetworkBehaviour
    {
        public const int EXECUTION_ORDER = 100;
        // Materials for each player's color
        public HardwareRig hardwareRig;
        public NetworkHand leftHand;
        public NetworkHand rightHand;
        public GameObject headset;

        [HideInInspector]
        public NetworkTransform networkTransform;

        protected virtual void Awake()
        {
            networkTransform = GetComponent<NetworkTransform>();
        }

        // As we are in shared topology, having the StateAuthority means we are the local user
        public virtual bool IsLocalNetworkRig => Object && Object.HasStateAuthority;

        public override void Spawned()
        {

            base.Spawned();
            if (IsLocalNetworkRig)
            {
                hardwareRig = FindObjectOfType<HardwareRig>();
                if (hardwareRig == null) Debug.LogError("[NetworkRig] Missing HardwareRig in the scene");
            }
        }
        public override void FixedUpdateNetwork()
        {
            base.FixedUpdateNetwork();

            // Update the rig at each network tick for local player. The NetworkTransform will forward this to other players
            if (IsLocalNetworkRig && hardwareRig)
            {
                RigState rigState = hardwareRig.RigState;
                ApplyLocalStateToRigParts(rigState);
                ApplyLocalStateToHandPoses(rigState);
            }
        }

        protected virtual void ApplyLocalStateToRigParts(RigState rigState)
        {
            transform.position = rigState.playAreaPosition;
            transform.rotation = rigState.playAreaRotation;
            leftHand.ApplyChange(rigState.leftHandPosition, rigState.leftHandRotation);
            rightHand.ApplyChange(rigState.rightHandPosition, rigState.rightHandRotation);
            headset.transform.position = rigState.headsetPosition;
            headset.transform.rotation = rigState.headsetRotation;
        }

        protected virtual void ApplyLocalStateToHandPoses(RigState rigState)
        {
            // we update the hand pose info. It will trigger on network hands OnHandCommandChange on all clients, and update the hand representation accordingly
            leftHand.HandCommand = rigState.leftHandCommand;
            rightHand.HandCommand = rigState.rightHandCommand;
        }

        public override void Render()
        {
        }

        void LateUpdate()
        {

            if (IsLocalNetworkRig && hardwareRig)
            {
                RigState rigState = hardwareRig.RigState;
                ApplyLocalStateToRigParts(rigState);
                ApplyLocalStateToHandPoses(rigState);
            }
        }
    }
}