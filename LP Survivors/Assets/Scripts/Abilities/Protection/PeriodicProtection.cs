using UnityEngine;

/// <summary>
/// Absorbs one incoming attack when its shield is charged.
/// </summary>
[CreateAssetMenu(fileName = "PeriodicProtection", menuName = "LP Survivors/Protection/Periodic")]
public class PeriodicProtection : ProtectionStrategy
{
    [Header("Shield Settings")]
    [SerializeField] private float rechargeDuration = 5f; // Duration in seconds for the shield to recharge after absorbing an attack.

    public float RechargeDuration => rechargeDuration; // Public property to access the recharge duration of the shield.

    /// Indicates that this protection does not absorb any damage.
    public override int CalculateDamage(int incomingDamage)
    {
        return incomingDamage;
    }

    /// Indicates that this protection does not absorb any damage.
    public override bool AbsorbsDamage()
    {
        return false;
    }

    /// Returns the player's normal movement speed without any modifications.
    public override float GetMovementSpeed(float currentSpeed)
    {
        return currentSpeed;
    }
}