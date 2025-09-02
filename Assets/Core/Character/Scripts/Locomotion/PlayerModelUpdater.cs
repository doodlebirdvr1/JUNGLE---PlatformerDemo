using Core.Networking;
using Core.Systems.CosmeticSystem;
using MyGame.Core.Locomotion;
using NaughtyAttributes;
using PlayerServices.Players;
using Tools.Physics;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

public class PlayerModelUpdater : MonoBehaviour
{
    private const string LEFT_HAND_OBJECT_NAME = "Hand.L";
    private const string RIGHT_HAND_OBJECT_NAME = "Hand.R";


    [Header("Character")]
    [SerializeField]
    private Transform _oldCharacter;
    [SerializeField]
    private Transform _newCharacter;
    [Header("Dependencies")]
    [SerializeField]
    private RotationOverride _headRotation;
    [SerializeField]
    private PlayerControllable _playerControllable;
    [SerializeField]
    private CellphoneManager _cellPhoneManager;
    [SerializeField]
    private NetworkedCosmeticData _networkedCosmeticData;
    [Header("LeftHand")]
    [SerializeField]
    private NetworkHand _leftNetworkHand;
    [SerializeField]
    private DisplacementToVelocityConverter _displacementToVelocityConverterLeft;
    [Header("RightHand")]
    [SerializeField]
    private NetworkHand _rightNetworkHand;
    [SerializeField]
    private DisplacementToVelocityConverter _displacementToVelocityConverterRight;

    private Transform _oldLeftHand;
    private Transform _newLeftHand;

    private Transform _oldRightHand;
    private Transform _newRightHand;


    [Button]
    public void SetupRig()
    {
        SetReferences();
        SetupCharacter();
        SetupPlayerControllable();
        SetupCosmetics();

        SetupHands(_oldLeftHand, _newLeftHand, _leftNetworkHand, _displacementToVelocityConverterLeft);
        SetupHands(_oldRightHand, _newRightHand, _rightNetworkHand, _displacementToVelocityConverterRight);
    }

    private void SetReferences()
    {
        TryGetChildByName(_oldCharacter, LEFT_HAND_OBJECT_NAME, out _oldLeftHand);
        TryGetChildByName(_oldCharacter, RIGHT_HAND_OBJECT_NAME, out _oldRightHand);
        TryGetChildByName(_newCharacter, LEFT_HAND_OBJECT_NAME, out _newLeftHand);
        TryGetChildByName(_newCharacter, RIGHT_HAND_OBJECT_NAME, out _newRightHand);

#if UNITY_EDITOR
        PrefabUtility.UnpackPrefabInstance(_newCharacter.gameObject, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
#endif

    }

    private void SetupCharacter()
    {
        Animator animator = _newCharacter.AddComponent<Animator>();
        animator.runtimeAnimatorController = _oldCharacter.GetComponent<Animator>().runtimeAnimatorController;
        Transform[] children = _newCharacter.GetComponentsInChildren<Transform>();
        string headname = _headRotation.transform.GetChild(0).name;


        if (TryGetChildByName(_newCharacter, headname, out Transform head))
        {
            _headRotation.transform.parent = head.parent;
            head.parent = _headRotation.transform;
            //to destroy once we have an anchor for head as part of the model
            _headRotation.transform.GetChild(0).gameObject.SetActive(false);
        }

        _cellPhoneManager.transform.parent = _newLeftHand.parent;
    }

    private void SetupHands(Transform oldHand, Transform newHand, NetworkHand networkHand, DisplacementToVelocityConverter displacementToVelocityConverter)
    {
        FastIKFabric newIK = newHand.GetOrAddComponent<FastIKFabric>();
        HandRepresenter newRep = newHand.GetOrAddComponent<HandRepresenter>();

        HandRepresenter oldRep = oldHand.GetComponent<HandRepresenter>();
        FastIKFabric oldIK = oldHand.GetComponent<FastIKFabric>();
        newIK.ChainLength = oldIK.ChainLength;
        newIK.Target = oldIK.Target;
        newIK.Iterations = oldIK.Iterations;
        newIK.Delta = oldIK.Delta;

        Transform[] children = _newCharacter.GetComponentsInChildren<Transform>();

        for (int i = 0; i < children.Length; i++)
        {
            if (children[i].name.Equals(oldIK.Pole.name))
            {
                newIK.Pole = children[i];
                break;
            }
        }

        newIK.SnapBackStrength = oldIK.SnapBackStrength;
        newRep.animator = _newCharacter.GetComponent<Animator>();
        newRep.isLeftHand = oldRep.isLeftHand;
        networkHand.handRepresenter = newRep;
        displacementToVelocityConverter.targetTransform = newHand;

    }

    private void SetupPlayerControllable()
    {
        string bodyVisualName = _playerControllable.bodyVisual.name;
        string armVisualName = _playerControllable.armsVisual.name;
        string faceVisualName = _playerControllable.facesVisual.name;

        if (TryGetChildByName(_newCharacter, bodyVisualName, out Transform body))
        {
            _playerControllable.bodyVisual = body.gameObject;
        }

        if (TryGetChildByName(_newCharacter, armVisualName, out Transform arm))
        {
            _playerControllable.armsVisual = arm.gameObject;
        }

        if (TryGetChildByName(_newCharacter, faceVisualName, out Transform face))
        {
            _playerControllable.facesVisual = face.gameObject;
        }
    }

    private void SetupCosmetics()
    {
        if (TryGetChildByName(_newCharacter, "HeadAnchor", out Transform head))
        {
            _networkedCosmeticData.hatAnchor = head;
        }

        if (TryGetChildByName(_newCharacter, "EyeAnchor", out Transform eyes))
        {
            _networkedCosmeticData.eyesAnchor = eyes;
        }

        if (TryGetChildByName(_newCharacter, "MouthAnchor", out Transform mouth))
        {
            _networkedCosmeticData.mouthAnchor = mouth;
        }

        if (TryGetChildByName(_newCharacter, "Player_body", out Transform body))
        {
            _networkedCosmeticData.rendererBody = body.GetComponent<SkinnedMeshRenderer>();
        }

        if (TryGetChildByName(_newCharacter, "Player_arms", out Transform arms))
        {
            _networkedCosmeticData.rendererArms = arms.GetComponent<SkinnedMeshRenderer>();
        }
    }

    //TODO: Optimize to search in bulk instead of loop/object
    private bool TryGetChildByName(Transform parent, string name, out Transform childTransform)
    {
        Transform[] children = parent.GetComponentsInChildren<Transform>(true);

        for (int i = 0; i < children.Length; i++)
        {
            if (children[i].name.Equals(name))
            {
                childTransform = children[i].transform;
                return true;
            }
        }

        Debug.LogError($"{parent.name} does not contain {name} check if the parent is correct or if the names were updated");
        childTransform = null;
        return false;
    }

}
