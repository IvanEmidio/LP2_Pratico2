using UnityEngine;

/// <summary>
/// Protection that periodically absorbs one incoming attack.
/// </summary>
[CreateAssetMenu(fileName = "PeriodicProtection", menuName = "LP Survivors/Protection/Periodic")]
public class PeriodicProtection : ProtectionStrategy
{
    [Header("Shield Settings")]
    [SerializeField] private float rechargeDuration = 5f; // Duration in seconds for the shield to recharge after absorbing an attack.

    public float RechargeDuration => rechargeDuration; // Public property to access the recharge duration.

    /// Indicates that this protection can absorb one incoming attack if it is charged.
    public override int CalculateDamage(int incomingDamage)
    {
        return incomingDamage;
    }

    /// Indicates that this protection can absorb one incoming attack if it is charged.
    public override bool TryAbsorbDamage(ref bool isCharged)
    {
        if (!isCharged)
            return false;

        isCharged = false;
        return true;
    }

    /// Returns the player's normal movement speed without any modifications.
    public override float GetMovementSpeed(float currentSpeed)
    {
        return currentSpeed;
    }
}