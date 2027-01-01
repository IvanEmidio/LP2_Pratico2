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

    /// Text element to display the description of the currently selected ability.
    [Header("Ability Description")]
    [SerializeField] private TMPro.TMP_Text abilityDescriptionText;

    private bool isMenuOpen; // Flag to track the menu's open/closed state.

    /// <summary>
    /// Initializes the ability menu by setting up button listeners and ensuring the menu is closed at the start of the game.
    /// </summary>
    private void Start()
    {
        menuPanel.SetActive(false); // Ensure the menu is closed at the start of the game.
        UpdateAbilityDescription("Select an ability to see its description.");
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
        UpdateSelectedAbilityDescription(); // Update the ability description to show the currently selected ability.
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
        simpleButton.interactable = abilityManager.UnlockedWeapons.Contains(simpleWeapon); // Enable the Simple weapon button if the ability is unlocked.
        fanButton.interactable = abilityManager.UnlockedWeapons.Contains(fanWeapon); // Enable the Fan weapon button if the ability is unlocked.
        pierceButton.interactable = abilityManager.UnlockedWeapons.Contains(pierceWeapon); // Enable the Pierce weapon button if the ability is unlocked.

        normalMovementButton.interactable = abilityManager.UnlockedMovements.Contains(normalMovement); // Enable the Normal movement button if the ability is unlocked.
        sprintButton.interactable = abilityManager.UnlockedMovements.Contains(sprintMovement); // Enable the Sprint movement button if the ability is unlocked.
        ghostButton.interactable = abilityManager.UnlockedMovements.Contains(ghostMovement); // Enable the Ghost movement button if the ability is unlocked.

        normalProtectionButton.interactable = abilityManager.UnlockedProtections.Contains(normalProtection); // Enable the Normal protection button if the ability is unlocked.
        heavyButton.interactable = abilityManager.UnlockedProtections.Contains(heavyProtection); // Enable the Heavy protection button if the ability is unlocked.
        periodicButton.interactable = abilityManager.UnlockedProtections.Contains(periodicProtection); // Enable the Periodic protection button if the ability is unlocked.

        UpdateButtonColor(simpleButton, abilityManager.SelectedWeapon == simpleWeapon); // Update the visual state of the Simple weapon button based on whether it is currently selected.
        UpdateButtonColor(fanButton, abilityManager.SelectedWeapon == fanWeapon); // Update the visual state of the Fan weapon button based on whether it is currently selected.
        UpdateButtonColor(pierceButton, abilityManager.SelectedWeapon == pierceWeapon); // Update the visual state of the Pierce weapon button based on whether it is currently selected.

        UpdateButtonColor(normalMovementButton, abilityManager.SelectedMovement == normalMovement); // Update the visual state of the Normal movement button based on whether it is currently selected.
        UpdateButtonColor(sprintButton, abilityManager.SelectedMovement == sprintMovement); // Update the visual state of the Sprint movement button based on whether it is currently selected.
        UpdateButtonColor(ghostButton, abilityManager.SelectedMovement == ghostMovement); // Update the visual state of the Ghost movement button based on whether it is currently selected.

        UpdateButtonColor(normalProtectionButton, abilityManager.SelectedProtection == normalProtection); // Update the visual state of the Normal protection button based on whether it is currently selected.
        UpdateButtonColor(heavyButton, abilityManager.SelectedProtection == heavyProtection); // Update the visual state of the Heavy protection button based on whether it is currently selected.
        UpdateButtonColor(periodicButton, abilityManager.SelectedProtection == periodicProtection); // Update the visual state of the Periodic protection button based on whether it is currently selected.
    }

    /// <summary>
    /// Selects the Simple weapon.
    /// </summary>
    public void SelectSimpleWeapon()
    {
        abilityManager.SelectWeapon(simpleWeapon);
        UpdateAbilityDescription("Automatically fires one projectile towards the nearest enemy."); // Update the ability description text to show the selected weapon's description.
        RefreshAbilityButtons();
    }

    /// <summary>
    /// Selects the Fan weapon.
    /// </summary>
    public void SelectFanWeapon()
    {
        abilityManager.SelectWeapon(fanWeapon);
        UpdateAbilityDescription("Fires five projectiles in a spread pattern, dealing less damage per projectile."); // Update the ability description text to show the selected weapon's description.
        RefreshAbilityButtons();
    }

    /// <summary>
    /// Selects the Pierce weapon.
    /// </summary>
    public void SelectPierceWeapon()
    {
        abilityManager.SelectWeapon(pierceWeapon);
        UpdateAbilityDescription("	Fires a projectile that can pierce through multiple enemies."); // Update the ability description text to show the selected weapon's description.
        RefreshAbilityButtons();
    }

    /// <summary>
    /// Selects the Normal movement ability.
    /// </summary>
    public void SelectNormalMovement()
    {
        abilityManager.SelectMovement(normalMovement);
        UpdateAbilityDescription("Moves at a normal speed."); // Update the ability description text to show the selected movement's description.
        RefreshAbilityButtons();
    }

    /// <summary>
    /// Selects the Sprint movement ability.
    /// </summary>
    public void SelectSprintMovement()
    {
        abilityManager.SelectMovement(sprintMovement);
        UpdateAbilityDescription("Increases the player's movement speed."); // Update the ability description text to show the selected movement's description.
        RefreshAbilityButtons();
    }

    /// <summary>
    /// Selects the Ghost movement ability.
    /// </summary>
    public void SelectGhostMovement()
    {
        abilityManager.SelectMovement(ghostMovement);
        UpdateAbilityDescription("Reduces movement speed but allows the player to pass through enemies."); // Update the ability description text to show the selected movement's description.
        RefreshAbilityButtons();
    }

    /// <summary>
    /// Selects the Normal protection ability.
    /// </summary>
    public void SelectNormalProtection()
    {
        abilityManager.SelectProtection(normalProtection);
        UpdateAbilityDescription("Provides no additional damage reduction or special protection."); // Update the ability description text to show the selected protection's description.
        RefreshAbilityButtons();
    }

    /// <summary>
    /// Selects the Heavy protection ability.
    /// </summary>
    public void SelectHeavyProtection()
    {
        abilityManager.SelectProtection(heavyProtection);
        UpdateAbilityDescription("Reduces incoming damage but limits the player's maximum movement speed."); // Update the ability description text to show the selected protection's description.
        RefreshAbilityButtons();
    }

    /// <summary>
    /// Selects the Periodic protection ability.
    /// </summary>
    public void SelectPeriodicProtection()
    {
        abilityManager.SelectProtection(periodicProtection);
        UpdateAbilityDescription("Absorbs one incoming hit and recharges after a cooldown."); // Update the ability description text to show the selected protection's description.
        RefreshAbilityButtons();
    }

    /// <summary>
    /// Updates the visual appearance of an ability button.
    /// </summary>
    private void UpdateButtonColor(Button button, bool isSelected)
    {
        ColorBlock colors = button.colors;

        // Change the button's color based on whether it is selected or not.
        if (isSelected)
        {
            colors.normalColor = Color.green;
            colors.selectedColor = Color.green;
        }
        else
        {
            colors.normalColor = Color.white;
            colors.selectedColor = Color.white;
        }

        button.colors = colors; // Apply the updated color settings to the button.
    }

    /// <summary>
    /// Updates the ability description displayed in the menu.
    /// </summary>
    private void UpdateAbilityDescription(string description)
    {
        abilityDescriptionText.text = description;
    }

    /// <summary>
    /// Displays the description of the currently selected ability.
    /// </summary>
    private void UpdateSelectedAbilityDescription()
    {
        if (abilityManager.SelectedWeapon == simpleWeapon)
            UpdateAbilityDescription("Automatically fires one projectile towards the nearest enemy.");
        else if (abilityManager.SelectedWeapon == fanWeapon)
            UpdateAbilityDescription("Fires five projectiles in a spread pattern, dealing less damage per projectile.");
        else if (abilityManager.SelectedWeapon == pierceWeapon)
            UpdateAbilityDescription("Fires a projectile that can pierce through multiple enemies.");
    }
}
