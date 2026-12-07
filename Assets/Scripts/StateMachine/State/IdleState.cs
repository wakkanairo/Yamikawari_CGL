using UnityEngine;

public class IdleState : EnemyState
{
    private Mover _mover;

    private void Awake() => _mover = GetComponentInParent<Mover>();

    public override void Enter() => _mover?.Stop();
}