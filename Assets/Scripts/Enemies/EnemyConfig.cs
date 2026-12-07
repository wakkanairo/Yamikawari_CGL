using UnityEngine;

[CreateAssetMenu(fileName = "EnemyConfig", menuName = "Arena/Enemy Config")]
public class EnemyConfig : ScriptableObject
{
    [SerializeField] private string _displayName = "Enemy";
    [SerializeField] private EnemyUnit _prefab;

    [SerializeField] private float _maxHealth = 100f;
    [SerializeField] private float _moveSpeed = 3.5f;

    public string DisplayName => _displayName;
    public EnemyUnit Prefab => _prefab;
    public float MaxHealth => _maxHealth;
    public float MoveSpeed => _moveSpeed;
}