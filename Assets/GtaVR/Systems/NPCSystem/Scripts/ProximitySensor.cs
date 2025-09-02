using System.Collections.Generic;
using Fusion;
using Interactions;
using UnityEngine;

public abstract class ProximitySensor<T> : MonoBehaviour
{
    [SerializeField] 
    protected NetworkObject networkObject;
    [Header("Detection Settings")]
    [SerializeField] protected float detectionRadius = 4f;
    [SerializeField] protected float detectionHeight = 2f;
    [SerializeField] protected LayerMask detectionLayer;
    [SerializeField] protected float checkInterval = 0.5f;

    protected readonly HashSet<T> _detected = new HashSet<T>();
    private float _nextCheckTime;

    protected virtual void Update()
    {
        if (Time.time >= _nextCheckTime)
        {
            _nextCheckTime = Time.time + checkInterval;
            CheckProximity();
        }
    }

    private void CheckProximity()
    {
        Vector3 center = transform.position;
        Vector3 point1 = center + Vector3.up * (detectionHeight * 0.5f);
        Vector3 point2 = center - Vector3.up * (detectionHeight * 0.5f);

        Collider[] hits = Physics.OverlapCapsule(point1, point2, detectionRadius, detectionLayer);
        HashSet<T> current = new HashSet<T>();

        foreach (var hit in hits)
        {
            if (hit.TryGetComponent(out T target))
            {
                current.Add(target);
                if (!_detected.Contains(target))
                {
                    _detected.Add(target);
                    OnEnter(target);
                }
            }
        }

        List<T> toRemove = new List<T>();
        foreach (var obj in _detected)
        {
            if (!current.Contains(obj))
            {
                OnExit(obj);
                toRemove.Add(obj);
            }
        }

        foreach (var obj in toRemove)
        {
            _detected.Remove(obj);
        }
    }

    protected abstract void OnEnter(T obj);
    protected abstract void OnExit(T obj);

    protected virtual void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Vector3 center = transform.position;
        Vector3 up = Vector3.up * (detectionHeight * 0.5f);
        Vector3 point1 = center + up;
        Vector3 point2 = center - up;

        Gizmos.DrawWireSphere(point1, detectionRadius);
        Gizmos.DrawWireSphere(point2, detectionRadius);

        Vector3[] directions = new Vector3[]
        {
            Vector3.forward,
            Vector3.back,
            Vector3.left,
            Vector3.right
        };

        foreach (var dir in directions)
        {
            Vector3 offset = dir * detectionRadius;
            Gizmos.DrawLine(point1 + offset, point2 + offset);
        }
    }

    protected virtual void OnDestroy()
    {
        foreach (var obj in _detected)
        {
            OnExit(obj);
        }
        _detected.Clear();
    }
}
