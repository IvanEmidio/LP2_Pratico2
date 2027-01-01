using UnityEngine;
using System;

/// <summary>
/// This class manages the player's health, including taking damage, and handling invulnerability periods after taking damage.
/// </summary>
public class PlayerHealth : MonoBehaviour, IDamageable
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 100; // The maximum health of the player.

    /// The current health of the player, initialized to maxHealth at the start of the game.
    private int currentHealth;

    [Header("Damage Settings")]
    [SerializeField] private float invulnerabilityDuration = 1.5f; // Duration of invulnerability after taking damage, in seconds.

    [Header("Visual Feedback")]
    [SerializeField] private SpriteRenderer playerSpriteRenderer; // Reference to the player's SpriteRenderer for visual feedback during invulnerability.

    [Header("Protection Ability")]
    [SerializeField] private ProtectionStrategy activeProtection; // The currently active protection ability that modifies how damage is handled.

    private bool periodicShieldCharged = true;

    private float blinkInterval = 0.1f; // Interval at which the player's sprite will blink during invulnerability, in seconds.
    private float blinkTimer; // Timer to track the blinking effect during invulnerability.
    private bool isSpriteVisible = true; // Flag to track the visibility state of the player's sprite during invulnerability.

    private bool isInvulnerable; // Flag to indicate if the player is currently invulnerable.
    private float invulnerabilityTimer; // Timer to track the remaining invulnerability time.

    /// <summary>
    /// Gets the currently active protection ability.
    /// </summary>
    public ProtectionStrategy ActiveProtection => activeProtection;

    /// <summary>
    /// Gets the player's current health.
    /// </summary>
    public int CurrentHealth => currentHealth;
    
    /// <summary>
    /// Gets the player's maximum health.
    /// </summary>
    public int MaxHealth => maxHealth;

    /// <summary>
    /// Gets whether the periodic shield is currently charged.
    /// </summary>
    public bool IsPeriodicShieldCharged => periodicShieldCharged;

    /// <summary>
    /// Gets the remaining time until the periodic shield recharges.
    /// </summary>
    public float PeriodicShieldTimeRemaining
    {
        get
        {   
            // If the periodic shield is charged, there is no remaining time.
            if (periodicShieldCharged)
                return 0f;

            return Mathf.Max(0f, activeProtection is PeriodicProtection periodicProtection
                ? periodicProtection.RechargeDuration - periodicShieldTimer
                : 0f); // Return the remaining recharge time for the periodic shield, ensuring it doesn't go below zero.
        }
    }

    /// <summary>
    /// Gets the recharge duration of the active periodic shield.
    /// </summary>
    public float PeriodicShieldRechargeDuration
    {
        get
        {
            if (activeProtection is PeriodicProtection periodicProtection)
                return periodicProtection.RechargeDuration;

            return 0f;
        }
    }

    private float periodicShieldTimer;  // Timer to track the recharge time for the periodic shield.

    private bool periodicShieldInitialized; // Flag to indicate if the periodic shield has been initialized.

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
                playerSpriteRenderer.enabled = true; // Ensure the player's sprite is visible after invulnerability ends
                isSpriteVisible = true; // Reset the visibility state for future invulnerability periods
            }
        }

        if(isInvulnerable)
        {
            blinkTimer -= Time.deltaTime; // Update the blink timer for visual feedback during invulnerability

            if (blinkTimer <= 0)
            {
                isSpriteVisible = !isSpriteVisible; // Toggle the visibility state of the player's sprite
                playerSpriteRenderer.enabled = isSpriteVisible; // Update the SpriteRenderer's enabled state based on the visibility flag
                blinkTimer = blinkInterval; // Reset the blink timer for the next toggle
            }
        }

        // Recharge the periodic shield only while it is selected.
        if (activeProtection is PeriodicProtection periodicProtection && !periodicShieldCharged)
        {
            periodicShieldTimer += Time.deltaTime; // Update the recharge timer for the periodic shield

            // Check if the recharge duration has been reached to recharge the shield
            if (periodicShieldTimer >= periodicProtection.RechargeDuration)
            {
                periodicShieldCharged = true;
                periodicShieldTimer = 0f;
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

        // Check if the active protection absorbs the attack.
        if (activeProtection != null)
        {
            // If the active protection is a PeriodicProtection, check if it can absorb the damage.
            if (activeProtection.TryAbsorbDamage(ref periodicShieldCharged))
                return;

            damageAmount = activeProtection.CalculateDamage(damageAmount); // Calculate the reduced damage based on the active protection strategy.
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

    /// <summary>
    /// Changes the currently active protection ability.
    /// </summary>
    /// <param name="newProtection">The protection strategy to activate.</param>
    public void SetProtection(ProtectionStrategy newProtection)
    {
        if (newProtection == null)
            return;

        activeProtection = newProtection; // Set the new protection strategy as the active protection.

        // If the new protection is a PeriodicProtection and it hasn't been initialized yet, initialize it.
        if (activeProtection is PeriodicProtection && !periodicShieldInitialized)
        {
            periodicShieldCharged = true;
            periodicShieldTimer = 0f;
            periodicShieldInitialized = true;
        }
    }
}
