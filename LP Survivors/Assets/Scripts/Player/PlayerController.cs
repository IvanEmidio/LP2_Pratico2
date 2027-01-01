using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

/// <summary>
/// Controls the player's movement based on input actions.
/// </summary>
public class PlayerController : MonoBehaviour
{
    // Movement speed of the player
    [Header("Movement Settings")]
    [SerializeField] private float movementSpeed = 5f;

    // Reference to the player's input action for movement
    [Header("Input Settings")]
    [SerializeField] private InputActionReference moveAction;

    // Reference to the player's rigidbody component
    [Header("Components")]
    [SerializeField] private Rigidbody2D playerRigidBody;

    /// Reference to the active movement strategy (Normal, Sprint, Ghost)
    [Header("Movement Ability")]
    [SerializeField] private MovementStrategy activeMovement;

    /// Indicates whether the player can pass through enemies based on the active movement strategy.
    [Header("Collision Settings")]
    [SerializeField] private Collider2D playerCollider;

    private bool isGhostActive; // Flag to indicate if the ghost movement ability is currently active.

    // Set to keep track of colliders that should be ignored for collision detection
    private readonly HashSet<Collider2D> ignoredEnemyColliders = new HashSet<Collider2D>(); 

    private Vector2 movementInput;

    /// <summary>
    /// Enables the move action when the script is enabled.
    /// </summary>
    private void OnEnable()
    {
        if(moveAction != null)
        {
            moveAction.action.Enable();
        }
    }
    
    /// <summary>
    /// Disables the move action when the script is disabled.
    /// </summary>
    private void OnDisable()
    {
        if(moveAction != null)
        {
            moveAction.action.Disable();
        }
    }

    /// <summary>
    /// Reads the player's movement input
    /// </summary>
    private void Update()
    {
        if (moveAction == null)
        {
            return;
        }

        //UpdateGhostCollision();

        // Read the movement input from the InputActionReference and store it in the movementInput variable.
        movementInput = moveAction.action.ReadValue<Vector2>();
        
        // Clamp the movement input to ensure it doesn't exceed a magnitude of 1, preventing faster diagonal movement.
        movementInput = Vector2.ClampMagnitude(movementInput, 1f);

    }

    /// <summary>
    /// Moves the player based on the input and the active movement strategy. 
    /// This method is called at a fixed interval to ensure consistent physics updates.
    /// </summary>
    private void FixedUpdate()
    {
        float currentSpeed = movementSpeed;

        if (activeMovement != null)
            currentSpeed = activeMovement.GetMovementSpeed(currentSpeed);

        PlayerHealth playerHealth = GetComponent<PlayerHealth>();

        if (playerHealth != null && playerHealth.ActiveProtection != null)
            currentSpeed = playerHealth.ActiveProtection.GetMovementSpeed(currentSpeed);

        Vector2 movement = movementInput * currentSpeed;

        playerRigidBody.MovePosition(
            playerRigidBody.position + movement * Time.fixedDeltaTime
        );
    }

    /// <summary>
    /// Changes the currently active movement ability.
    /// </summary>
    /// <param name="newMovement">The movement strategy to activate.</param>
    public void SetMovement(MovementStrategy newMovement)
    {
        if (newMovement == null)
            return;

        activeMovement = newMovement;
    }

    /// <summary>
    /// Updates the player's collision settings based on the active movement strategy.
    /// If the active movement strategy allows passing through enemies, the player's collider will ignore collisions with
    /// enemy colliders. Otherwise, collisions will be enabled.
    /// </summary>
    private void UpdateGhostCollision()
    {
        bool shouldBeGhost = activeMovement != null && 
            activeMovement.CanPassThroughEnemies; // Determine if the player should be in ghost mode based on the active movement strategy.
        
        if(shouldBeGhost == isGhostActive)
            return;
        
        isGhostActive = shouldBeGhost; // Update the ghost mode status.

        // Update the collision settings for all enemy colliders in the 
        // ignoredEnemyColliders set based on the current ghost mode status.
        foreach (Collider2D enemyCollider in ignoredEnemyColliders)
        {
            if (enemyCollider != null)
                Physics2D.IgnoreCollision(playerCollider, enemyCollider, isGhostActive);
        }
    }
}

    

