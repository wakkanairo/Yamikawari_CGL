using UnityEngine;

[CreateAssetMenu(fileName = "RangedConfig", menuName = "Combat/Weapons/Ranged Config 2D")]
public class RangedWeaponConfig : WeaponConfig
{
    [SerializeField] private ProjectileForRangedWeapon _projectilePrefab;
    [SerializeField] private float _projectileSpeed = 12f;
    [SerializeField] private LayerMask _targetLayer;
    [SerializeField] private int _countOfArrows;

    public ProjectileForRangedWeapon ProjectilePrefab => _projectilePrefab;
    public float ProjectileSpeed => _projectileSpeed;
    public int CountOfArrows => _countOfArrows;

    public override IWeapon CreateInstance() => new RangedWeapon(this);
}