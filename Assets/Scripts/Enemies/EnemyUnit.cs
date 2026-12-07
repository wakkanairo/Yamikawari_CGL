using System;
using UnityEngine;

[RequireComponent(typeof(Health))]
public class EnemyUnit : MonoBehaviour
{
    private IPoolableComponent[] _poolables;
    private Health _health;
    private TargetSensor _sensor;
    private bool _isInitialized;

    public EnemyConfig Config { get; private set; }

    private void EnsureInitialized()
    {
        if (_isInitialized) return;

        _poolables = GetComponentsInChildren<IPoolableComponent>(includeInactive: true);
        _health = GetComponent<Health>();
        _sensor = GetComponentInChildren<TargetSensor>();
        _isInitialized = true;
    }

    public void Activate(EnemyConfig config, Vector3 position, Quaternion rotation, Transform forcedTarget = null)
    {
        EnsureInitialized();

        Config = config;
        transform.SetPositionAndRotation(position, rotation);
        gameObject.SetActive(true);

        for (int i = 0; i < _poolables.Length; i++)
            _poolables[i].OnSpawnFromPool(config);

        if (forcedTarget != null && _sensor != null)
            _sensor.SetForcedTarget(forcedTarget);
    }

    public void Deactivate()
    {
        EnsureInitialized();

        for (int i = 0; i < _poolables.Length; i++)
            _poolables[i].OnReturnToPool();

        gameObject.SetActive(false);
    }

}