using UnityEngine;

/// <summary>
/// Controls projectile movement and basic combat properties.
/// </summary>
public class Projectile : MonoBehaviour
{
    [Header("Movement Settings")]
    private Vector2 direction;
    private float projectileSpeed;

    [Header("Combat Settings")]
    private int damage;
    private int maxTargets;
    private int targetsHit;

    /// <summary>
    /// Initializes the projectile with its firing characteristics.
    /// </summary>
    /// <param name="newDirection">The direction in which the projectile travels.</param>
    /// <param name="newSpeed">The projectile's movement speed.</param>
    /// <param name="newDamage">The damage dealt to each enemy.</param>
    /// <param name="newMaxTargets">The maximum number of enemies the projectile can hit.</param>
    public void Initialize(Vector2 newDirection, float newSpeed, int newDamage, int newMaxTargets)
    {
        direction = newDirection.normalized;
        projectileSpeed = newSpeed;
        damage = newDamage;
        maxTargets = newMaxTargets;
        targetsHit = 0;
    }

    private void Update()
    {
        transform.position += (Vector3)(direction * projectileSpeed * Time.deltaTime);
    }
}