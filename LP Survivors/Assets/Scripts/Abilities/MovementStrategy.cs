using UnityEngine;

/// <summary>
/// Base class for all player movement strategies.
/// </summary>
public abstract class MovementStrategy : ScriptableObject
{
    /// <summary>
    /// Calculates the movement speed for this ability.
    /// </summary>
    /// <param name="normalSpeed">The player's normal movement speed.</param>
    /// <returns>The resulting movement speed.</returns>
    public abstract float GetMovementSpeed(float normalSpeed);

    /// <summary>
    /// Determines whether the player can pass through enemies.
    /// </summary>
    public abstract bool CanPassThroughEnemies { get; }
}
