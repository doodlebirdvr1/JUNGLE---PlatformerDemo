using UnityEngine;
using Core.Shared;
namespace Core.Networking
{
    public class HardwareRig : MonoBehaviour
    {
        public HardwareHand leftHand;
        public HardwareHand rightHand;
        // public HardwareHeadset headset;
        public GameObject headset;
        public GameObject playArea;

        private RigState _rigState = default;

        public virtual RigState RigState
        {
            get
            {
                _rigState.playAreaPosition = playArea.transform.position;
                _rigState.playAreaRotation = playArea.transform.rotation;
                _rigState.leftHandPosition = leftHand.HandPosition;
                _rigState.leftHandRotation = leftHand.HandRotation;
                _rigState.rightHandPosition = rightHand.HandPosition;
                _rigState.rightHandRotation = rightHand.HandRotation;
                _rigState.headsetPosition = headset.transform.position;
                _rigState.headsetRotation = headset.transform.rotation;
                _rigState.leftHandCommand = leftHand.handCommand;
                _rigState.rightHandCommand = rightHand.handCommand;

                return _rigState;
            }
        }
    }
}
