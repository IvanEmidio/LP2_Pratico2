using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Displays the recharge progress of the player's periodic shield.
/// </summary>
public class ShieldCooldownUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private Slider cooldownSlider;

    /// <summary>
    /// Updates the cooldown slider based on the player's periodic shield status. 
    /// If the shield is charged, the slider is set to its maximum value. 
    /// If the shield is recharging, the slider reflects the remaining recharge time.
    /// </summary>
    private void Update()
    {
        if (playerHealth == null || cooldownSlider == null)
            return;

        bool isPeriodicActive = playerHealth.ActiveProtection is PeriodicProtection;

        cooldownSlider.gameObject.SetActive(isPeriodicActive);

        if (!isPeriodicActive)
            return;

        if (playerHealth.IsPeriodicShieldCharged)
        {
            cooldownSlider.value = cooldownSlider.maxValue;
        }
        else
        {
            float remainingTime = playerHealth.PeriodicShieldTimeRemaining;
            float rechargeDuration = playerHealth.PeriodicShieldRechargeDuration;

            cooldownSlider.value = rechargeDuration - remainingTime;
        }
    }
}
