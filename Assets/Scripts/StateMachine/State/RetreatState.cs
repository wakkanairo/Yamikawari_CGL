using UnityEngine;

public class RetreatState : EnemyState
{
    private Mover _mover;

    private void Awake() => _mover = GetComponentInParent<Mover>();

    public override void Tick(Transform target)
    {
        if (target == null) return;

        Vector2 awayDirection = (Vector2)transform.position - (Vector2)target.position;
        _mover.Move(awayDirection);
        _mover.AimAt(target.position);
    }

    public override void Exit() => _mover?.Stop();
}