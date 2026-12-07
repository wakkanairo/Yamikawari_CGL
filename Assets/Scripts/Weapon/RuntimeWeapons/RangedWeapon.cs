using System.Collections.Generic;
using UnityEngine;

public class RangedWeapon : IWeapon
{
    private readonly RangedWeaponConfig _config;
    private float _nextAttackTime;

    private readonly List<ProjectileForRangedWeapon> _pool;

    public float Damage => _config.Damage;
    public float AttackRange => _config.AttackRange;
    public bool IsReady => Time.time >= _nextAttackTime;

    public RangedWeapon(RangedWeaponConfig config)
    {
        _config = config;
        _pool = new List<ProjectileForRangedWeapon>(_config.CountOfArrows);
    }

    public void EquipInit(Transform weaponPivot) { }
    public void UnequipCleanup() { }

    public void TryAttack(Transform attacker, IWeapon rootWeapon)
    {
        if (!IsReady || _config.ProjectilePrefab == null) return;
        _nextAttackTime = Time.time + _config.Cooldown;

        ProjectileForRangedWeapon proj = GetPooledProjectile();
        proj.transform.position = attacker.position;
        proj.transform.rotation = attacker.rotation;

        proj.Initialize(attacker, rootWeapon, rootWeapon.Damage, _config.ProjectileSpeed, _config.TargetLayer);
    }

    private ProjectileForRangedWeapon GetPooledProjectile()
    {
        for (int i = 0; i < _pool.Count; i++)
        {
            if (!_pool[i].gameObject.activeInHierarchy)
                return _pool[i];
        }

        var newProj = Object.Instantiate(_config.ProjectilePrefab);
        _pool.Add(newProj);
        return newProj;
    }

    public void ApplyHitEffects(Transform attacker, Health victim, float calculatedDamage)
    {
        victim.TakeDamage(calculatedDamage, attacker);
    }
}