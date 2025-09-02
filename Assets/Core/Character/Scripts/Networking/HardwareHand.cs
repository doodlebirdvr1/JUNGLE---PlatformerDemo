using UnityEngine;
using UnityEngine.InputSystem;
using Core.Shared;

namespace Core.Networking
{
    public class HardwareHand : MonoBehaviour
    {
        [SerializeField] private RigPart _rigPart;
        [SerializeField] private InputActionReference _triggerValueAction;
        [SerializeField] private InputActionReference _gripValueAction;
        [SerializeField] private InputActionReference _thumbAllAction;
        [SerializeField] private InputActionReference _thumbAllTouchAction;

        private InputAction TriggerValueInputAction => _triggerValueAction?.action;
        private InputAction GripValueInputAction => _gripValueAction?.action;
        private InputAction ThumbAllInputAction => _thumbAllAction?.action;
        private InputAction ThumbAllTouchInputAction => _thumbAllTouchAction?.action;

        public HandCommand handCommand;
        public bool isGrabbing = false;
        [SerializeField] private float _gripThreshold = 0.5f;
        public RigPart RigPart => _rigPart;
        public Transform HandTransform => transform;
        public Vector3 HandPosition => transform.localPosition;
        public Quaternion HandRotation => transform.rotation;



        private void Awake()
        {
            handCommand = new HandCommand();
            handCommand.gripAxisCommand = 0;
            handCommand.triggerAxisCommand = 0;
            handCommand.thumbAxisCommand = 0;
        }

        private void OnEnable()
        {
            if (ThumbAllInputAction == null || ThumbAllTouchInputAction == null) return;
            ThumbAllInputAction.performed += ctx => ThumbVisualToggle(1);
            ThumbAllInputAction.canceled += ctx => ThumbVisualToggle(0);
            //ThumbAllTouchInputAction.performed += ctx => ThumbVisualToggle(0.5f);
            //ThumbAllTouchInputAction.canceled += ctx => ThumbVisualToggle(0);
        }

        private void OnDisable()
        {
            if (ThumbAllInputAction == null || ThumbAllTouchInputAction == null) return;
            ThumbAllInputAction.performed -= ctx => ThumbVisualToggle(1);
            ThumbAllInputAction.canceled -= ctx => ThumbVisualToggle(0);
            //ThumbAllTouchInputAction.performed -= ctx => ThumbVisualToggle(0.5f);
            //ThumbAllTouchInputAction.canceled -= ctx => ThumbVisualToggle(0);
        }

        private void ThumbVisualToggle(float value)
        {
            handCommand.thumbAxisCommand = value;
        }

        private void Update()
        {
            if (GripValueInputAction != null)
            {
                var rawValue = GripValueInputAction.ReadValue<float>();
                handCommand.gripAxisCommand = Mathf.Clamp(rawValue, 0, 1);

                isGrabbing = handCommand.gripAxisCommand >= _gripThreshold;
            }
            if (TriggerValueInputAction != null)
            {
                var rawValue = TriggerValueInputAction.ReadValue<float>();
                handCommand.triggerAxisCommand = Mathf.Clamp(rawValue, 0, 1);
            }
        }
    }
}
