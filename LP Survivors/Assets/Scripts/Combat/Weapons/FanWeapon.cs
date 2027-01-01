using UnityEngine;

/// <summary>
/// Weapon that fires a fan of projectiles in a spread pattern.
/// </summary>
[CreateAssetMenu(fileName = "FanWeapon", menuName = "LP Survivors/Weapons/Fan")]
public class FanWeapon : WeaponStrategy
{
    [Header("Projectile Settings")]
    [SerializeField] private GameObject projectilePrefab; // The prefab for the projectile to be fired.
    [SerializeField] private float projectileSpeed = 10f; // The speed at which the projectile travels.
    [SerializeField] private int damage = 5; // The damage dealt by the projectile.

    [Header("Fan Settings")]
    [SerializeField] private float fanAngle = 60f; // The total angle covered by the fan pattern.
    [SerializeField] private int projectileCount = 5; // The number of projectiles to fire in a fan pattern.

    /// <summary>
    /// Fires a fan of projectiles from the specified fire point in the given direction.
    /// </summary>
    /// <param name="firePoint">The point from which the weapon fires.</param>
    /// <param name="direction">The direction in which the weapon fires.</param>
    public override void Fire(Transform firePoint, Vector2 direction)
    {
        if(projectilePrefab == null || firePoint == null)
        {
            return;
        }

        float angleStep = fanAngle / (projectileCount - 1); // Calculate the angle step between each projectile
        float startAngle = -fanAngle / 2f; // Starting angle for the first projectile

        float directionAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg; // Calculate the angle of the firing direction

        for (int i = 0; i < projectileCount; i++)
        {
            float currentAngle = directionAngle + startAngle + (i * angleStep); // Calculate the current angle for this projectile

            Vector2 projectileDirection = new Vector2(
                Mathf.Cos(currentAngle * Mathf.Deg2Rad), 
                Mathf.Sin(currentAngle * Mathf.Deg2Rad)); // Calculate the direction vector for this projectile

            GameObject projectileObject = Instantiate(projectilePrefab, 
                firePoint.position, 
                Quaternion.identity); // Instantiate the projectile at the fire point's position

            Projectile projectile = projectileObject.GetComponent<Projectile>();

            if(projectile != null)
            {
                projectile.Initialize(projectileDirection, projectileSpeed, damage, 1, firePoint.root); // Initialize the projectile with direction, speed, and damage
            }
        }
    }
    
}
