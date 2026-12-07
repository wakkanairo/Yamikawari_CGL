using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Mover : MonoBehaviour, IPoolableComponent
{
    [SerializeField] private float _moveSpeed = 3.5f;
    [SerializeField] private Transform _aimPivot;

    private Rigidbody2D _entity;
    private Vector2 _desiredDirection;
    
    private void Awake()
    {
        _entity = GetComponent<Rigidbody2D>();
        _entity.gravityScale = 0f;
        _entity.freezeRotation = true;
    }

    public void OnSpawnFromPool(EnemyConfig config)
    {
        _moveSpeed = config.MoveSpeed;
        Stop();
    }

    public void OnReturnToPool()
    {
        Stop();
    }

    public void Move(Vector2 direction)
    {
        _desiredDirection = direction.sqrMagnitude > 1f ? direction.normalized : direction;
    }

    public void Stop()
    {
        _desiredDirection = Vector2.zero;
        if (_entity != null)
            _entity.linearVelocity = Vector2.zero;
    }

    public void AimAt(Vector2 worldTarget)
    {
        Transform pivot = _aimPivot != null ? _aimPivot : transform;
        Vector2 dir = worldTarget - (Vector2)pivot.position;
        if (dir.sqrMagnitude < 0.0001f) return;

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        pivot.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    private void FixedUpdate()
    {
        _entity.linearVelocity = _desiredDirection * _moveSpeed;
    }
}