using UnityEngine;

public class RagdollActivator : MonoBehaviour
{
    [SerializeField] 
    private Animator _animator;
    [SerializeField] 
    private Rigidbody _mainRigidbody;
    [SerializeField]
    private Collider _mainCollider;
    [SerializeField]
    private Rigidbody[] _ragdollBodies;
    [SerializeField]
    private Collider[] _ragdollColliders;

    private Vector3[] _originalPositions;
    private Quaternion[] _originalRotations;
    private Transform[] _boneTransforms;

    void Awake()
    {
        _boneTransforms = new Transform[_ragdollBodies.Length];
        _originalPositions = new Vector3[_ragdollBodies.Length];
        _originalRotations = new Quaternion[_ragdollBodies.Length];

        for (int i = 0; i < _ragdollBodies.Length; i++)
        {
            _boneTransforms[i] = _ragdollBodies[i].transform;
            _originalPositions[i] = _boneTransforms[i].localPosition;
            _originalRotations[i] = _boneTransforms[i].localRotation;
        }

        SetRagdollState(false);
    }

    public void SetRagdollState(bool isRagdoll, Vector3 additionalForce = default)
    {
        if (isRagdoll)
        {
            _animator.enabled = false;
            _mainCollider.enabled = false;
            
            foreach (var rb in _ragdollBodies)
            {
                rb.isKinematic = false;
                rb.linearVelocity = _mainRigidbody.linearVelocity + additionalForce;
                rb.angularVelocity = _mainRigidbody.angularVelocity;
            }

            _mainRigidbody.isKinematic = true;
            _mainRigidbody.detectCollisions = false;
        }
        else
        {
            foreach (var rb in _ragdollBodies)
            {
                rb.isKinematic = true;
            }

            _mainRigidbody.detectCollisions = true;
            _mainCollider.enabled = true;
            _mainRigidbody.isKinematic = true;
        }

        foreach (var col in _ragdollColliders)
        {
            col.enabled = isRagdoll;
        }
    }

    public void ResetRagdollPose()
    {
        for (int i = 0; i < _boneTransforms.Length; i++)
        {
            _boneTransforms[i].localPosition = _originalPositions[i];
            _boneTransforms[i].localRotation = _originalRotations[i];
        }
        
        _animator.enabled = true;
        _mainCollider.enabled = true;
    }
}