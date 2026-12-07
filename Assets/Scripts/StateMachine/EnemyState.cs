using UnityEngine;

public abstract class EnemyState : MonoBehaviour, IEnemyState
{
    [SerializeField] private EnemyTransition[] _transitions;

    public EnemyState GetNextState(Transform target)
    {
        if (_transitions == null) return null;

        for (int i = 0; i < _transitions.Length; i++)
        {
            EnemyTransition transition = _transitions[i];
            if (transition != null && transition.TargetState != null && transition.ShouldTrigger(target))
                return transition.TargetState;
        }

        return null;
    }

    public virtual void Enter() { }
    public virtual void Tick(Transform target) { }
    public virtual void Exit() { }
}