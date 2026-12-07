using System;
using UnityEngine;

public class Health : MonoBehaviour, IPoolableComponent
{
    [SerializeField] private float _maxHealth = 100f;
    [SerializeField] private bool _deactivateOnDeath;
    private float _currentHealth;
    private IDamageReceiver _damagePipeline;

    private void Awake()
    {
        _currentHealth = _maxHealth;
    }

    public void OnSpawnFromPool(EnemyConfig config) => ResetHealth(config.MaxHealth);
    public void OnReturnToPool() { }

    private void ResetHealth(float maxHealth)
    {
        _maxHealth = Mathf.Max(1f, maxHealth);
        _currentHealth = _maxHealth;
    }

    public void TakeDamage(float amount, Transform attacker = null)
    {
        if (amount <= 0f) return;

        if (_damagePipeline != null)
            _damagePipeline.ReceiveDamage(amount, attacker);
        else
            ApplyRawDamage(amount);
    }

    public void Heal(float amount)
    {
        if (_currentHealth <= 0f) return;
        _currentHealth = Mathf.Min(_maxHealth, _currentHealth + amount);
    }

    private void ApplyRawDamage(float finalAmount)
    {
        _currentHealth = Mathf.Max(0f, _currentHealth - finalAmount);

        if (_currentHealth <= 0f)
        {
            gameObject.SetActive(false);
        }
    }
}