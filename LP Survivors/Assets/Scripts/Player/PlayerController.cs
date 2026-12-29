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

        movementInput = moveAction.action.ReadValue<Vector2>();
        

        movementInput = Vector2.ClampMagnitude(movementInput, 1f);

    }

    /// <summary>
    /// Moves the player based on the input received in Update. 
    /// This is done in FixedUpdate to ensure consistent physics calculations.
    /// </summary>
    private void FixedUpdate()
    {
        if(playerRigidBody == null)
        {
            return;
        }

        Vector2 movement = movementInput * movementSpeed * Time.fixedDeltaTime;
        playerRigidBody.MovePosition(playerRigidBody.position + movement);
    }
}

    

