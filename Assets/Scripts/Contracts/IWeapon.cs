using UnityEngine;

public interface IWeapon
{
    float Damage { get; }
    float AttackRange { get; }
    bool IsReady { get; }

    void EquipInit(Transform weaponPivot);
    void UnequipCleanup();

    void TryAttack(Transform attacker, IWeapon rootWeapon);

    void ApplyHitEffects(Transform attacker, Health victim, float calculatedDamage);
}