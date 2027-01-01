using UnityEngine;

/// <summary>
/// Provides the player's normal movement speed.
/// </summary>
[CreateAssetMenu(fileName = "NormalMovement", menuName = "LP Survivors/Movement/Normal")]
public class NormalMovement : MovementStrategy
{
    /// Indicates that the player cannot pass through enemies while using normal movement.
    public override bool CanPassThroughEnemies => false;

    // Returns the player's normal movement speed without any modifications.
    public override float GetMovementSpeed(float normalSpeed)
    {
        return normalSpeed;
    }
}
