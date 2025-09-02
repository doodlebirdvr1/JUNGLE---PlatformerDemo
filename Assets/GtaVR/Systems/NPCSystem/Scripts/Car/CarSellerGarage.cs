using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Fusion;
using DG.Tweening;
using TMPro;

public class CarSellerGarage : NetworkBehaviour, IStateAuthorityChanged
{
    [SerializeField] Transform _door;
    [SerializeField] private float _doorOpenHeight = 3.3f;
    [SerializeField] private float _openCloseDuration = 1f;


    [Networked, OnChangedRender(nameof(OnDoorStatChange))]
    public bool IsDoorOpen { get; private set; }

    public event Action OnDoorClosedEvent;
    public event Action OnDoorOpenEvent;

    private Vector3 _openPosition, _closedPosition;
    private Tween _doorTween;
    private HashSet<Collider> _objectsInTrigger = new HashSet<Collider>();
    private Collider _collider;

    public bool IsValid;

    void Start()
    {
        _closedPosition = _door.transform.localPosition;
        _openPosition = _door.transform.localPosition + Vector3.up * _doorOpenHeight;
        _collider = GetComponent<Collider>();
        _collider.enabled = false;

    }
    public override void Spawned()
    {
        base.Spawned();
        IsValid = true;
        if (IsDoorOpen)
        {
            _door.localPosition = _openPosition;
            OnDoorOpenEvent?.Invoke();
        }
        else
        {
            Debug.Log("Door close called register");
            OnDoorClosedEvent?.Invoke();
        }
    }


    public void OpenDoor()
    {
        _collider.enabled = true;
        _doorTween?.Kill();
        _doorTween = _door.DOLocalMove(_openPosition, _openCloseDuration)
           .SetEase(Ease.OutSine)
           .OnComplete(() =>
           {
               OnDoorOpenEvent?.Invoke();
           });
    }
    private void CloseDoor()
    {
        _doorTween?.Kill();
        _doorTween = _door.DOLocalMove(_closedPosition, _openCloseDuration)
            .SetEase(Ease.OutSine)
            .OnComplete(() =>
            {
                _collider.enabled = false;
                OnDoorClosedEvent?.Invoke();
            });
    }

    private void OnDoorStatChange()
    {
        //Debug.Log("Stat Change current value " + IsDoorOpen);
        if (HasStateAuthority) return;
        if (IsDoorOpen)
        {
            OpenDoor();
        }
        else
        {
            CloseDoor();
        }
    }


    private void OnTriggerEnter(Collider other)
    {
        _objectsInTrigger.Add(other);

        //Debug.Log("trigger added " + other.gameObject.name);
        //Debug.Log("triggers count" + _objectsInTrigger.Count);
        //if (!IsDoorOpen)
        //{
        //    IsDoorOpen = true;
        //    OpenDoor();
        //}
    }

    private void OnTriggerExit(Collider other)
    {
        _objectsInTrigger.Remove(other);
        //Debug.Log("trigger removed " + other.gameObject.name);
        //Debug.Log("triggers count" + _objectsInTrigger.Count);
        if (HasStateAuthority && _objectsInTrigger.Count == 0 && IsDoorOpen)
        {
            IsDoorOpen = false;
            CloseDoor();
        }
    }
    [Rpc(sources: RpcSources.All, targets: RpcTargets.StateAuthority)]
    public void RPC_ActivateGarage()
    {
        IsDoorOpen = true;
        StartCoroutine(CheckForDestroyedColliders());
        OpenDoor();
    }
    private IEnumerator CheckForDestroyedColliders()
    {
        var wait = new WaitForSeconds(0.5f);

        while (IsDoorOpen)
        {
            yield return wait;

            int before = _objectsInTrigger.Count;

            _objectsInTrigger.RemoveWhere(c => c == null);

            if (_objectsInTrigger.Count == 0 && before > 0 && IsDoorOpen)
            {
                IsDoorOpen = false;
                CloseDoor();
            }
        }
    }

    public void StateAuthorityChanged()
    {

        if (IsDoorOpen && HasStateAuthority)
        {
            //Debug.Log("Garage Change State Authority");
            //if (_objectsInTrigger.Count == 0)
            //{
            //    IsDoorOpen = false;
            //    CloseDoor();
            //    return;
            //}
            //RPC_ActivateGarage();
            StartCoroutine(CheckForDestroyedColliders());

        }
    }
}
