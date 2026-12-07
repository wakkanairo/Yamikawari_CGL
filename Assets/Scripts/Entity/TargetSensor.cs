using System;
using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public class TargetSensor : MonoBehaviour, IPoolableComponent
{
    [SerializeField] private float _radius = 8f;

    private CircleCollider2D _collider;
    private Transform _forcedTarget;

    public Transform CurrentTarget { get; private set; }
    public bool HasTarget => CurrentTarget != null && CurrentTarget.gameObject.activeInHierarchy;

    private void Awake()
    {
        _collider = GetComponent<CircleCollider2D>();
        _collider.isTrigger = true;
        _collider.radius = _radius;
    }

    public void OnSpawnFromPool(EnemyConfig enemyConfig)
    {
    }

    public void OnReturnToPool()
    {
        _forcedTarget = null;
        CurrentTarget = null;
    }
    
    public void SetForcedTarget(Transform target)
    {
        _forcedTarget = target;
        CurrentTarget = target;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_forcedTarget != null) return;

        if (other.TryGetComponent<MovePlayer>(out _))
        {
            CurrentTarget = other.transform;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (_forcedTarget != null) return;

        if (other.transform == CurrentTarget)
        {
            CurrentTarget = null;
        }
    }
}