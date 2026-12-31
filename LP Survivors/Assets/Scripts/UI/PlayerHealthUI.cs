using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// This class manages the player's health UI, updating the health slider based on the player's current health.
/// </summary>
public class PlayerHealthUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerHealth playerHealth; // Reference to the PlayerHealth script
    [SerializeField] private Slider healthSlider; // Reference to the UI Slider component representing health

    /// <summary>
    /// Initializes the health UI by subscribing to the player's health change events and setting the initial slider values.
    /// </summary>
    private void OnEnable()
    {
        
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged += UpdateHealthBar;
            
        }
    }

    /// <summary>
    /// Unsubscribes from the player's health change events when the UI is disabled to prevent memory leaks.
    /// </summary>
    private void OnDisable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged -= UpdateHealthBar;
        }
    }

    /// <summary>
    /// Updates the health slider based on the player's current and maximum health.
    /// </summary>
    /// <param name="currentHealth">The player's current health.</param>
    /// <param name="maxHealth">The player's maximum health.</param>
    private void UpdateHealthBar(int currentHealth, int maxHealth)
    {
        if (healthSlider != null)
        {
            // Update the health slider's value and maximum value based on the player's current and maximum health
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
    }
}
