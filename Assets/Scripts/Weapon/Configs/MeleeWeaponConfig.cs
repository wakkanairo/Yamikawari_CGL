using UnityEngine;

[CreateAssetMenu(fileName = "MeleeConfig", menuName = "Combat/Weapons/Melee Config")]
public class MeleeWeaponConfig : WeaponConfig
{
    [SerializeField] private MeleeHitboxView _hitboxPrefab;
    [SerializeField] private LayerMask _targetLayer;

    public MeleeHitboxView HitboxPrefab => _hitboxPrefab;
    public override IWeapon CreateInstance() => new MeleeWeapon(this);
}