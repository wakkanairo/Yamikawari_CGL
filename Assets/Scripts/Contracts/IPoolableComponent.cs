using UnityEngine;

public interface IPoolableComponent
{
    void OnSpawnFromPool(EnemyConfig enemyConfig);
    void OnReturnToPool();

}
