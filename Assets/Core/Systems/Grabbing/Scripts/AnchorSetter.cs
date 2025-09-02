using Fusion;
using Interactions;
using NaughtyAttributes;
using System.Collections;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

namespace Interactions
{
    public class AnchorSetter : MonoBehaviour
    {
        [SerializeField]
        private Grabber _grabber;
        [SerializeField]
        private BasicGrabbable _grabbable;

        [Button(nameof(CheckCurrentAnchor))]
        public void CheckCurrentAnchor()
        {
            _grabbable.grabber = _grabber;
            _grabbable.UpdateVisualAnchor(_grabber);
            _grabbable.Follow();
        }

        [Button(nameof(SetAnchor))]
        public void SetAnchor()
        {
            _grabbable.grabber = _grabber;
            _grabbable.UpdateVisualAnchor(_grabber);
            _grabbable.SetAnchor();
            _grabbable.transform.position = Vector3.zero;
#if UNITY_EDITOR
            PrefabUtility.ApplyPrefabInstance(_grabbable.gameObject, InteractionMode.AutomatedAction);
#endif
        }


    }
}