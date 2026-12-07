using UnityEngine;

public class ChaseState : EnemyState
{
    private Mover _mover;

    private void Awake() => _mover = GetComponentInParent<Mover>();

    public override void Tick(Transform target)
    {
        if (target == null) return;

        Vector2 direction = (Vector2)target.position - (Vector2)transform.position;
        _mover.Move(direction);
        _mover.AimAt(target.position);
    }

    public override void Exit() => _mover?.Stop();
}