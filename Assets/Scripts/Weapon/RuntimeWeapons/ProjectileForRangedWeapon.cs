using UnityEngine;

[RequireComponent(typeof(Collider2D), typeof(Rigidbody2D))]
public class ProjectileForRangedWeapon : MonoBehaviour
{
    [SerializeField] private float _lifeTime = 4f;

    private Rigidbody2D _array;
    private Transform _attacker;
    private IWeapon _rootWeapon;
    private float _damage;
    private LayerMask _targetLayer;
    private float _despawnTime;

    private void Awake()
    {
        _array = GetComponent<Rigidbody2D>();
        _array.gravityScale = 0f;
        GetComponent<Collider2D>().isTrigger = true;
    }

    public void Initialize(Transform attacker, IWeapon rootWeapon, float damage, float speed, LayerMask targetLayer)
    {
        _attacker = attacker;
        _rootWeapon = rootWeapon;
        _damage = damage;
        _targetLayer = targetLayer;
        _despawnTime = Time.time + _lifeTime;

        gameObject.SetActive(true);
        _array.linearVelocity = transform.right * speed;
    }

    private void Update()
    {
        if (Time.time >= _despawnTime)
        {
            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.transform == _attacker) return;
        if (((1 << other.gameObject.layer) & _targetLayer) == 0) return;

        if (other.TryGetComponent<Health>(out var victimHealth))
        {
            _rootWeapon?.ApplyHitEffects(_attacker, victimHealth, _damage);
            gameObject.SetActive(false);
        }
    }
}