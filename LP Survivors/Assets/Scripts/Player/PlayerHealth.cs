using UnityEngine;
using System;

/// <summary>
/// This class manages the player's health, including taking damage, and handling invulnerability periods after taking damage.
/// </summary>
public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 100; // The maximum health of the player.

    /// The current health of the player, initialized to maxHealth at the start of the game.
    private int currentHealth;

    [Header("Damage Settings")]
    [SerializeField] private float invulnerabilityDuration = 1.5f; // Duration of invulnerability after taking damage, in seconds.

    private bool isInvulnerable; // Flag to indicate if the player is currently invulnerable.
    private float invulnerabilityTimer; // Timer to track the remaining invulnerability time.

    /// <summary>
    /// Gets the player's current health.
    /// </summary>
    public int CurrentHealth => currentHealth;
    

    /// <summary>
    /// Gets the player's maximum health.
    /// </summary>
    public int MaxHealth => maxHealth;

    public event Action<int, int> OnHealthChanged; // Event triggered when the player's health changes.

    /// <summary>
    /// Initializes the player's health to the maximum value at the start of the game.
    /// </summary>
    private void Start()
    {
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(currentHealth, maxHealth); // Notify listeners of the initial health state.
    }

    /// <summary>
    /// Updates the invulnerability timer each frame and checks if the invulnerability period has ended.
    /// </summary>
    private void Update()
    {
        // Handle invulnerability timer
        if (isInvulnerable)
        {
            invulnerabilityTimer -= Time.deltaTime;
            // Check if the invulnerability period has ended
            if (invulnerabilityTimer <= 0)
            {
                isInvulnerable = false;
            }
        }
    }

    /// <summary>
    /// Applies damage to the player and activates temporary invulnerability.
    /// </summary>
    /// <param name="damageAmount">The amount of damage received.</param>
    public void TakeDamage(int damageAmount)
    {
        if (isInvulnerable || currentHealth <= 0 || damageAmount <= 0)
        {
            return;
        }

        currentHealth -= damageAmount; // Reduce current health by the damage amount

        if (currentHealth < 0)
        {
            currentHealth = 0;
        }

        isInvulnerable = true; // Set the player to be invulnerable after taking damage
        invulnerabilityTimer = invulnerabilityDuration; // Reset the invulnerability timer

        OnHealthChanged?.Invoke(currentHealth, maxHealth); // Notify listeners of the updated health state

        // Check if the player has died
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    /// <summary>
    /// Handles the player's death, including any necessary cleanup or game over logic.
    /// </summary>
    public void Die()
    {
        Debug.Log("Player has died.");
        // Implement death logic here (e.g., respawn, game over screen, etc.)

        gameObject.SetActive(false); // Deactivate the player object for now.
    }

    /// <summary>
    /// Temporarily tests the player's damage system.
    /// </summary>
    [ContextMenu("Test Take Damage")]
    private void TestTakeDamage()
    {
        TakeDamage(25);
    }
}
