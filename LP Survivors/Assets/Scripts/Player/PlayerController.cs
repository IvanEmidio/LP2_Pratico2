using UnityEngine;
using UnityEngine.InputSystem;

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

        // If there is an active movement strategy, get the modified speed from it.
        if (activeMovement != null)
            currentSpeed = activeMovement.GetMovementSpeed(movementSpeed);

        Vector2 movement = movementInput * currentSpeed; // Calculate the movement vector based on input and speed.

        playerRigidBody.MovePosition(
            playerRigidBody.position + movement * Time.fixedDeltaTime); // Move the player to the new position based on the calculated movement vector.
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
}

    

