using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Linq;

/// <summary>
/// Controls the ability menu UI and handles player interactions with it.
/// </summary>
public class AbilityMenuController : MonoBehaviour
{
    [Header("Menu Settings")]
    [SerializeField] private GameObject menuPanel; // Reference to the ability menu GameObject.

    [Header("Input")]
    [SerializeField] private InputActionReference toggleMenuAction; // Reference to the input action for toggling the ability menu.

    [Header("Ability Manager")]
    [SerializeField] private PlayerAbilityManager abilityManager; // Reference to the PlayerAbilityManager to manage the player's abilities.

    /// Ability buttons for weapons, movements, and protections.
    [Header("Weapon Buttons")]
    [SerializeField] private Button simpleButton;
    [SerializeField] private Button fanButton;
    [SerializeField] private Button pierceButton;

    // Movement buttons for normal, sprint, and ghost abilities.
    [Header("Movement Buttons")]
    [SerializeField] private Button normalMovementButton;
    [SerializeField] private Button sprintButton;
    [SerializeField] private Button ghostButton;

    // Protection buttons for normal, heavy, and periodic shield abilities.
    [Header("Protection Buttons")]
    [SerializeField] private Button normalProtectionButton;
    [SerializeField] private Button heavyButton;
    [SerializeField] private Button periodicButton;

    /// Weapon abilities available to the player.
    [Header("Weapon Abilities")]
    [SerializeField] private WeaponStrategy simpleWeapon;
    [SerializeField] private WeaponStrategy fanWeapon;
    [SerializeField] private WeaponStrategy pierceWeapon;

    /// Movement abilities available to the player.
    [Header("Movement Abilities")]
    [SerializeField] private MovementStrategy normalMovement;
    [SerializeField] private MovementStrategy sprintMovement;
    [SerializeField] private MovementStrategy ghostMovement;

    /// Protection abilities available to the player.
    [Header("Protection Abilities")]
    [SerializeField] private ProtectionStrategy normalProtection;
    [SerializeField] private ProtectionStrategy heavyProtection;
    [SerializeField] private ProtectionStrategy periodicProtection;

    private bool isMenuOpen; // Flag to track the menu's open/closed state.

    /// <summary>
    /// Initializes the ability menu by setting up button listeners and ensuring the menu is closed at the start of the game.
    /// </summary>
    private void Start()
    {
        menuPanel.SetActive(false); // Ensure the menu is closed at the start of the game.
        isMenuOpen = false; // Initialize the menu state to closed.
    }

    /// <summary>
    /// Enables the input action for toggling the ability menu when the script is enabled.
    /// </summary>
    private void OnEnable()
    {
        if (toggleMenuAction != null)
        {
            toggleMenuAction.action.performed += ToggleMenu; // Subscribe to the toggle menu action to listen for input events.
            toggleMenuAction.action.Enable(); // Enable the input action to start listening for menu toggle inputs.
        }
    }

    /// <summary>
    /// Disables the input action for toggling the ability menu when the script is disabled.
    /// </summary>
    private void OnDisable()
    {
        if (toggleMenuAction != null)
        {
            toggleMenuAction.action.performed -= ToggleMenu; // Unsubscribe from the toggle menu action to prevent memory leaks.
            toggleMenuAction.action.Disable(); // Disable the input action to stop listening for menu toggle inputs.
        }
    }

    /// <summary>
    /// Opens or closes the ability menu.
    /// </summary>
    private void ToggleMenu(InputAction.CallbackContext context)
    {
        if (isMenuOpen)
            CloseMenu(); // If the menu is currently open, close it.
        else
            OpenMenu(); // If the menu is currently closed, open it.
    }

    /// <summary>
    /// Opens the ability menu and pauses the game.
    /// </summary>
    private void OpenMenu()
    {
        isMenuOpen = true; // Set the menu state to open.
        RefreshAbilityButtons(); // Update the interactable state of all ability buttons based on unlocked abilities.
        menuPanel.SetActive(true); // Activate the menu panel to make it visible.
        Time.timeScale = 0f; // Pause the game by setting the time scale to zero.
    }

    /// <summary>
    /// Closes the ability menu and resumes the game.
    /// </summary>
    private void CloseMenu()
    {
        isMenuOpen = false; // Set the menu state to closed.
        menuPanel.SetActive(false); // Deactivate the menu panel to hide it.
        Time.timeScale = 1f; // Resume the game by setting the time scale back to normal.
    }

    /// <summary>
    /// Updates the interactable state of all ability buttons.
    /// </summary>
    private void RefreshAbilityButtons()
    {
        simpleButton.interactable = abilityManager.UnlockedWeapons.Contains(simpleWeapon);
        fanButton.interactable = abilityManager.UnlockedWeapons.Contains(fanWeapon);
        pierceButton.interactable = abilityManager.UnlockedWeapons.Contains(pierceWeapon);

        normalMovementButton.interactable = abilityManager.UnlockedMovements.Contains(normalMovement);
        sprintButton.interactable = abilityManager.UnlockedMovements.Contains(sprintMovement);
        ghostButton.interactable = abilityManager.UnlockedMovements.Contains(ghostMovement);

        normalProtectionButton.interactable = abilityManager.UnlockedProtections.Contains(normalProtection);
        heavyButton.interactable = abilityManager.UnlockedProtections.Contains(heavyProtection);
        periodicButton.interactable = abilityManager.UnlockedProtections.Contains(periodicProtection);
    }
}
