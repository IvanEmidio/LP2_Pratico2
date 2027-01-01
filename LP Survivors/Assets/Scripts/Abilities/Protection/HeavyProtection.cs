using UnityEngine;

/// <summary>
/// Protection that reduces incoming damage but limits movement speed.
/// </summary>
[CreateAssetMenu(fileName = "HeavyProtection", menuName = "LP Survivors/Protection/Heavy")]
public class HeavyProtection : ProtectionStrategy
{
    [Header("Protection Settings")]
    [SerializeField] private float damageMultiplier = 0.5f; // Multiplier for incoming damage, reducing it by 50%.
    [SerializeField] private float maximumSpeed = 4f; // Maximum movement speed allowed while this protection is active.

    /// Calculates the reduced damage based on the incoming damage and the damage multiplier.
    public override int CalculateDamage(int incomingDamage)
    {
        return Mathf.CeilToInt(incomingDamage * damageMultiplier);
    }

    /// Indicates that this protection does not absorb any damage.
    public override bool TryAbsorbDamage(ref bool isCharged)
    {
        return false;
    }

    /// Returns the player's movement speed, ensuring it does not exceed the maximum speed allowed by this protection.
    public override float GetMovementSpeed(float currentSpeed)
    {
        return Mathf.Min(currentSpeed, maximumSpeed);
    }
}