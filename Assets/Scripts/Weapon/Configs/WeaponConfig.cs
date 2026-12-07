using UnityEngine;

public abstract class WeaponConfig : ScriptableObject
{
    [SerializeField] private float _damage = 10f;
    [SerializeField] private float _cooldown = 0.8f;
    [SerializeField] private float _attackRange = 2.0f;
    [SerializeField] private LayerMask _targetLayer;


    public float Damage => _damage;
    public float Cooldown => _cooldown;
    public float AttackRange => _attackRange;
    public LayerMask TargetLayer => _targetLayer;


    public abstract IWeapon CreateInstance();
    
}