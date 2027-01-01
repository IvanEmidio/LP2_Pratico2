using UnityEngine;

/// <summary>
/// A simple weapon that fires a single projectile in a specified direction.
/// </summary>
[CreateAssetMenu(fileName = "SimpleWeapon", menuName = "LP Survivors/Weapons/Simple")]
public class SimpleWeapon : WeaponStrategy
{
    [Header("Projectile Settings")]
    [SerializeField] private GameObject projectilePrefab; // The prefab for the projectile to be fired.
    [SerializeField] private float projectileSpeed = 10f; // The speed at which the projectile travels.
    [SerializeField] private int damage = 10; // The damage dealt by the projectile.

    /// <summary>
    /// Fires a projectile from the specified fire point in the given direction.
    /// </summary>
    /// <param name="firePoint">The point from which the weapon fires.</param>
    /// <param name="direction">The direction in which the weapon fires.</param>
    /// <exception cref="System.NotImplementedException"></exception>
    public override void Fire(Transform firePoint, Vector2 direction)
    {
        if(projectilePrefab == null || firePoint == null)
        {
            return;
        }

        // Instantiate the projectile at the fire point's position and rotation
        GameObject projectileObject = Instantiate(projectilePrefab, 
            firePoint.position, 
            Quaternion.identity);

        Projectile projectile = projectileObject.GetComponent<Projectile>();

        if (projectile != null)
        {
            projectile.Initialize(direction, projectileSpeed, damage, 1, firePoint.root); // Initialize the projectile with direction, speed, and damage
        }
    }
}
