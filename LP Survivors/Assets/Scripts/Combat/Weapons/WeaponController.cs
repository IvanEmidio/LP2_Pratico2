using UnityEngine;

/// <summary>
/// Controls the player's active weapon and automatic firing behaviour.
/// </summary>
public class WeaponController : MonoBehaviour
{
    [Header("Weapon Settings")]
    [SerializeField] private WeaponStrategy activeWeapon;
    [SerializeField] private Transform firePoint;

    [Header("Target Detection")]
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private float detectionRadius = 15f;

    private float fireTimer;

    /// <summary>
    /// Updates the weapon controller each frame, handling automatic firing at the nearest enemy within range.
    /// </summary>
    private void Update()
    {
        if (activeWeapon == null || firePoint == null)
            return;

        fireTimer -= Time.deltaTime;

        if (fireTimer <= 0f)
        {
            Transform target = FindNearestEnemy();

            if (target != null)
            {
                Vector2 direction = (target.position - firePoint.position).normalized;

                activeWeapon.Fire(firePoint, direction);

                fireTimer = activeWeapon.FireInterval;
            }
        }
    }

    /// <summary>
    /// Finds the nearest enemy within the detection radius.
    /// </summary>
    /// <returns>The transform of the nearest enemy, or null if none is found.</returns>
    private Transform FindNearestEnemy()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(
            transform.position,
            detectionRadius,
            enemyLayer
        );

        Transform nearestEnemy = null;
        float nearestDistance = float.MaxValue;

        foreach (Collider2D enemy in enemies)
        {
            float distance = Vector2.Distance(transform.position, enemy.transform.position);

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestEnemy = enemy.transform;
            }
        }

        return nearestEnemy;
    }

    /// <summary>
    /// Changes the currently active weapon.
    /// </summary>
    /// <param name="newWeapon">The weapon strategy to activate.</param>
    public void SetWeapon(WeaponStrategy newWeapon)
    {
        if (newWeapon == null)
            return;

        activeWeapon = newWeapon;
    }
}
