using UnityEngine;

/// <summary>
/// Base class for all player protection strategies.
/// </summary>
public abstract class ProtectionStrategy : ScriptableObject
{
    /// <summary>
    /// Calculates the damage received after applying protection.
    /// </summary>
    /// <param name="incomingDamage">The original incoming damage.</param>
    /// <returns>The resulting damage.</returns>
    public abstract int CalculateDamage(int incomingDamage);

    /// <summary>
    /// Determines whether this protection absorbs the incoming attack.
    /// </summary>
    /// <returns>True if the attack is completely absorbed.</returns>
    public abstract bool AbsorbsDamage();

    /// <summary>
    /// Returns the maximum movement speed allowed by this protection.
    /// </summary>
    /// <param name="currentSpeed">The speed calculated by the movement ability.</param>
    /// <returns>The resulting maximum speed.</returns>
    public abstract float GetMovementSpeed(float currentSpeed);
}
