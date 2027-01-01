using UnityEngine;

/// <summary>
/// Base class for all player protection strategies.
/// </summary>
public abstract class ProtectionStrategy : ScriptableObject
{
    /// <summary>
    /// Calculates the damage received after applying protection.
    /// </summary>
    public abstract int CalculateDamage(int incomingDamage);

    /// <summary>
    /// Attempts to absorb an incoming attack.
    /// </summary>
    /// <param name="isCharged">Indicates whether the shield is charged.</param>
    /// <returns>True if the attack was absorbed.</returns>
    public abstract bool TryAbsorbDamage(ref bool isCharged);

    /// <summary>
    /// Returns the maximum movement speed allowed by this protection.
    /// </summary>
    public abstract float GetMovementSpeed(float currentSpeed);
}