using UnityEngine;

public class AttackState : EnemyState
{
    private Mover _mover;
    private WeaponSlot _weaponSlot;

    private void Awake()
    {
        _mover = GetComponentInParent<Mover>();
        _weaponSlot = GetComponentInParent<WeaponSlot>();
    }

    public override void Enter() => _mover?.Stop();

    public override void Tick(Transform target)
    {
        if (target == null) return;

        _mover.AimAt(target.position);
        _weaponSlot.Attack(target);
    }
}