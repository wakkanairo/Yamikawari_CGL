using UnityEngine;

public class MeleeWeapon : IWeapon
{
    private readonly MeleeWeaponConfig _config;
    private float _nextAttackTime;

    private MeleeHitboxView _spawnedHitbox;
    private ContactFilter2D _contactFilter;

    private static readonly Collider2D[] HitsBuffer = new Collider2D[16];

    public float Damage => _config.Damage;
    public float AttackRange => _config.AttackRange;
    public bool IsReady => Time.time >= _nextAttackTime;

    public MeleeWeapon(MeleeWeaponConfig config)
    {
        _config = config;
        _contactFilter = new ContactFilter2D();
        _contactFilter.SetLayerMask(_config.TargetLayer);
        _contactFilter.useLayerMask = true;
        _contactFilter.useTriggers = true;
        
        _nextAttackTime = _config.Cooldown;
        
    }

    public void EquipInit(Transform weaponPivot)
    {
        if (_spawnedHitbox == null && _config.HitboxPrefab != null)
        {
            _spawnedHitbox = Object.Instantiate(_config.HitboxPrefab, weaponPivot);
            _spawnedHitbox.transform.localPosition = Vector3.zero;
            _spawnedHitbox.transform.localRotation = Quaternion.identity;
            Debug.Log(_spawnedHitbox);
        }
    }

    public void UnequipCleanup()
    {
        if (_spawnedHitbox != null)
        {
            _spawnedHitbox.gameObject.SetActive(false);
        }
    }

    public void TryAttack(Transform attacker, IWeapon rootWeapon)
    {
        if (!IsReady || _spawnedHitbox == null) return;


        _nextAttackTime = Time.time + _config.Cooldown;
        _spawnedHitbox.FlashVisual();

        int hitCount = Physics2D.OverlapCollider(_spawnedHitbox.HitCollider, _contactFilter, HitsBuffer);
        float finalDamage = rootWeapon.Damage;

        for (int i = 0; i < hitCount; i++)
        {
            Collider2D hit = HitsBuffer[i];
            if (hit.transform == attacker) continue;

            if (hit.TryGetComponent<Health>(out var victimHealth))
            {
                rootWeapon.ApplyHitEffects(attacker, victimHealth, finalDamage);
            }
        }
    }

    public void ApplyHitEffects(Transform attacker, Health victim, float calculatedDamage)
    {
        victim.TakeDamage(calculatedDamage, attacker);
    }
    
}