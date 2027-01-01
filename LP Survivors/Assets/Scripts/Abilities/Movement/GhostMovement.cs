using UnityEngine;

/// <summary>
/// Reduces the player's movement speed and allows passing through enemies.
/// </summary>
[CreateAssetMenu(fileName = "GhostMovement", menuName = "LP Survivors/Movement/Ghost")]
public class GhostMovement : MovementStrategy
{
    [SerializeField] private float speedMultiplier = 0.75f; // Multiplier for the player's movement speed when in ghost mode.
    public override bool CanPassThroughEnemies => true;

    public override float GetMovementSpeed(float normalSpeed)
    {
        return normalSpeed * speedMultiplier;
    }
}