using UnityEngine;

/// <summary>
/// Provides no additional damage protection.
/// </summary>
[CreateAssetMenu(fileName = "NormalProtection", menuName = "LP Survivors/Protection/Normal")]
public class NormalProtection : ProtectionStrategy
{
    /// Returns the incoming damage without any modifications, indicating no protection is applied.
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
