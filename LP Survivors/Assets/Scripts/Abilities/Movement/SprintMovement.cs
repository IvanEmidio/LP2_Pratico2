using UnityEngine;

/// <summary>
/// Increases the player's movement speed.
/// </summary>
[CreateAssetMenu(fileName = "SprintMovement", menuName = "LP Survivors/Movement/Sprint")]
public class SprintMovement : MovementStrategy
{
    [SerializeField] private float speedMultiplier = 1.5f; // Multiplier for the player's movement speed when sprinting.

    /// Indicates that the player cannot pass through enemies while sprinting.
    public override bool CanPassThroughEnemies => false;

    /// <summary>
    /// Calculates the movement speed for this ability.
    /// </summary>
    /// <param name="normalSpeed">The player's normal movement speed.</param>
    /// <returns>The resulting movement speed.</returns>
    public override float GetMovementSpeed(float normalSpeed)
    {
        return normalSpeed * speedMultiplier;
    }
}
