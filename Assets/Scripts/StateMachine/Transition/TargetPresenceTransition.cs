using UnityEngine;

public class TargetPresenceTransition : EnemyTransition
{
    [SerializeField] private bool _triggerWhenHasTarget = true;

    public override bool ShouldTrigger(Transform target)
    {
        bool hasTarget = target != null && target.gameObject.activeInHierarchy;
        return _triggerWhenHasTarget ? hasTarget : !hasTarget;
    }
}