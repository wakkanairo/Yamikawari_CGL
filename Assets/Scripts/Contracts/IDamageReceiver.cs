using UnityEngine;

public interface IDamageReceiver
{
    void ReceiveDamage(float amount, Transform attacker);
}