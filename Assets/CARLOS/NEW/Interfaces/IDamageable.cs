using UnityEngine;

public interface IDamageable
{
    /// <summary>
    /// Apply damage to the target. Requires a MonoBehaviour source to verify the attacker's status.
    /// </summary>
    void TakeDamage(float damageAmount, MonoBehaviour source);
}