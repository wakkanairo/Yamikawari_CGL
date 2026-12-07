using UnityEngine;

public class EnemyStateMachine : MonoBehaviour, IPoolableComponent
{
    [SerializeField] private EnemyState _initialState;

    private TargetSensor _sensor;
    private EnemyState _currentState;
    
    private void Awake()
    {
        _sensor = GetComponentInChildren<TargetSensor>();
    }

    private void Start()
    {
        if (_currentState == null && _initialState != null)
            SwitchState(_initialState);
    }

    public void OnSpawnFromPool(EnemyConfig config)
    {
        if (_initialState != null)
            SwitchState(_initialState);
    }

    public void OnReturnToPool()
    {
        if (_currentState != null)
        {
            _currentState.Exit();
            _currentState = null;
        }
    }

    private void Update()
    {
        if (_currentState == null) return;

        Transform target = _sensor.HasTarget ? _sensor.CurrentTarget : null;

        EnemyState nextState = _currentState.GetNextState(target);
        if (nextState != null && nextState != _currentState)
        {
            SwitchState(nextState);
        }

        _currentState.Tick(target);
    }

    public void SwitchState(EnemyState newState)
    {
        _currentState?.Exit();
        _currentState = newState;
        _currentState.Enter();
    }
}