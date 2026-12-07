using UnityEngine;

public class TargetDistanceTransition : EnemyTransition
{
    public enum Comparison { LessOrEqual, GreaterThan }

    [SerializeField] private Comparison _comparison = Comparison.LessOrEqual;
    [SerializeField] private bool _useWeaponAttackRange = true;
    [SerializeField] private float _rangeMultiplier = 1f;
    [SerializeField] private float _customDistance = 3f;

    private WeaponSlot _weaponSlot;

    private void Awake()
    {
        _weaponSlot = GetComponentInParent<WeaponSlot>();
    }

    public override bool ShouldTrigger(Transform target)
    {
        if (target == null) return false;

        float threshold = _useWeaponAttackRange && _weaponSlot != null
            ? _weaponSlot.AttackRange * _rangeMultiplier
            : _customDistance;

        float sqrDistance = ((Vector2)target.position - (Vector2)transform.position).sqrMagnitude;
        float sqrThreshold = threshold * threshold;

        return _comparison == Comparison.LessOrEqual
            ? sqrDistance <= sqrThreshold
            : sqrDistance > sqrThreshold;
    }
}