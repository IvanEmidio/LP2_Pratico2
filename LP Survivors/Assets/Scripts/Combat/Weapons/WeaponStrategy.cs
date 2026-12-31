using UnityEngine;

/// <summary>
/// Base Class for all weapon strategies.
/// </summary>
public abstract class WeaponStrategy : ScriptableObject
{
    [Header("Weapon Settings")]
    [SerializeField] private float fireInterval = 1f; // Time interval between consecutive shots, in seconds.

    public float FireInterval => fireInterval; // Public property to access the fire interval.

    /// <summary>
    /// Abstract method to be implemented by derived classes for firing the weapon.
    /// </summary>
    /// <param name="firePoint">The point from which the weapon fires.</param>
    /// <param name="direction">The direction in which the weapon fires.</param>
    public abstract void Fire(Transform firePoint, Vector2 direction); 
}
