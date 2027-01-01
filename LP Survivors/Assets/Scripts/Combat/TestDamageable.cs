using UnityEngine;

/// <summary>
/// Temporary target used to test projectile damage.
/// </summary>
public class TestDamageable : MonoBehaviour, IDamageable
{
    [SerializeField] private int health = 100;

    /// <summary>
    /// Applies damage to the test target.
    /// </summary>
    /// <param name="damageAmount">The amount of damage received.</param>
    public void TakeDamage(int damageAmount)
    {
        health -= damageAmount;

        if (health < 0)
            health = 0;

        Debug.Log("Test Target Health: " + health);

        if (health <= 0)
        {
            Debug.Log("Test Target Destroyed!");
            Destroy(gameObject);
        }
    }
}
