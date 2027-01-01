using UnityEngine;
using System.Collections.Generic;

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

    [Header("Lifetime Settings")]
    [SerializeField] private float lifetime = 5f; // The time in seconds before the projectile is automatically destroyed.
    private float lifetimeTimer; // Timer to track the remaining lifetime of the projectile.
    private Transform owner; 

    private Rigidbody2D projectileRigidBody; // Reference to the Rigidbody2D component for physics-based movement.

    /// <summary>
    /// Initializes the projectile's Rigidbody2D component when the projectile is instantiated. 
    /// This ensures that the projectile can interact with the physics system correctly.
    /// </summary>
    private void Awake()
    {
        projectileRigidBody = GetComponent<Rigidbody2D>();
    }

    private HashSet<IDamageable> damagedTargets = new HashSet<IDamageable>(); // Keeps track of targets that have already been damaged by this projectile.
    /// <summary>
    /// Initializes the projectile with its firing characteristics.
    /// </summary>
    /// <param name="newDirection">The direction in which the projectile travels.</param>
    /// <param name="newSpeed">The projectile's movement speed.</param>
    /// <param name="newDamage">The damage dealt to each enemy.</param>
    /// <param name="newMaxTargets">The maximum number of enemies the projectile can hit.</param>
    /// <param name="newOwner">The owner of the projectile, used to prevent friendly fire.</param>
    public void Initialize(Vector2 newDirection, float newSpeed, int newDamage, int newMaxTargets, Transform newOwner)
    {
        direction = newDirection.normalized;
        projectileSpeed = newSpeed;
        damage = newDamage;
        maxTargets = newMaxTargets;
        targetsHit = 0;
        owner = newOwner;

        damagedTargets.Clear(); // Clear the list of damaged targets when initializing a new projectile.
        lifetimeTimer = lifetime; // Reset the lifetime timer when initializing a new projectile.
    }

    /// <summary>
    /// Handles collision detection with other objects. 
    /// If the projectile collides with an object that implements IDamageable and is not the owner, 
    /// it applies damage and tracks the hit. 
    /// If the maximum number of targets is reached, the projectile is destroyed.
    /// </summary>
    /// <param name="other">The collider that triggered the collision.</param>
    private void OnTriggerEnter2D(Collider2D other)
    {
        IDamageable target = other.GetComponentInParent<IDamageable>();

        if (target == null)
            return;

        if (other.transform.root == owner.root)
            return;

        if (damagedTargets.Contains(target))
            return;

        target.TakeDamage(damage);
        damagedTargets.Add(target);

        targetsHit++;

        if (targetsHit >= maxTargets)
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Updates the projectile's lifetime timer and destroys the projectile when its lifetime expires. 
    /// </summary>
    private void Update()
    {
        lifetimeTimer -= Time.deltaTime;

        if (lifetimeTimer <= 0f)
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Moves the projectile in its specified direction at the defined speed. 
    /// This method is called at a fixed interval to ensure consistent physics updates.
    /// </summary>
    private void FixedUpdate()
    {
        if (lifetimeTimer <= 0f)
            return;

        Vector2 newPosition = projectileRigidBody.position
            + direction * projectileSpeed * Time.fixedDeltaTime;

        projectileRigidBody.MovePosition(newPosition);
    }
}