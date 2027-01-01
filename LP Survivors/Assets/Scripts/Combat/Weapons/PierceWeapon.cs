using UnityEngine;

/// <summary>
/// Weapon that fires a projectile capable of piercing multiple enemies.
/// </summary>
[CreateAssetMenu(fileName = "PierceWeapon", menuName = "LP Survivors/Weapons/Pierce")]
public class PierceWeapon : WeaponStrategy
{
    [Header("Projectile Settings")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private float projectileSpeed = 10f;
    [SerializeField] private int damage = 8;

    [Header("Pierce Settings")]
    [SerializeField] private int maxTargets = 3;

    /// <summary>
    /// Fires a projectile that can pierce multiple enemies.
    /// </summary>
    /// <param name="firePoint">The position from which the projectile is fired.</param>
    /// <param name="direction">The direction in which the projectile travels.</param>
    public override void Fire(Transform firePoint, Vector2 direction)
    {
        if (projectilePrefab == null || firePoint == null)
            return;

        GameObject projectileObject = Instantiate(
            projectilePrefab,
            firePoint.position,
            Quaternion.identity
        );

        Projectile projectile = projectileObject.GetComponent<Projectile>();

        if (projectile != null)
        {
            projectile.Initialize(direction, projectileSpeed, damage, maxTargets, firePoint.root); // Initialize the projectile with direction, speed, damage, and max targets
        }
    }
}
