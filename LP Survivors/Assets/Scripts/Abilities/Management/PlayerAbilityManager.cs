using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Manages the player's abilities, including movement and protection strategies.
/// </summary>
public class PlayerAbilityManager : MonoBehaviour
{
    [Header("Player Components")]
    [SerializeField] private WeaponController weaponController; // Reference to the WeaponController for weapon abilities.
    [SerializeField] private PlayerController playerController; // Reference to the PlayerController for movement abilities.
    [SerializeField] private PlayerHealth playerHealth; // Reference to the PlayerHealth for protection

    [Header("Initial Abilities")]
    [SerializeField] private WeaponStrategy initialWeapon; // The initial weapon strategy for the player.
    [SerializeField] private MovementStrategy initialMovement; // The initial movement strategy for the player.
    [SerializeField] private ProtectionStrategy initialProtection; // The initial protection strategy for the player

    [Header("Unlocked Abilities")]
    [SerializeField] private List<WeaponStrategy> unlockedWeapons = new List<WeaponStrategy>(); // List of unlocked weapon strategies.
    [SerializeField] private List<MovementStrategy> unlockedMovements = new List<MovementStrategy>(); // List of unlocked movement strategies.
    [SerializeField] private List<ProtectionStrategy> unlockedProtections = new List<ProtectionStrategy>(); // List of unlocked protection strategies.

    [Header("Currently Selected Abilities")]
    private WeaponStrategy selectedWeapon; // The currently selected weapon strategy.
    private MovementStrategy selectedMovement; // The currently selected movement strategy.
    private ProtectionStrategy selectedProtection; // The currently selected protection strategy.

    /// <summary>
    /// Gets the unlocked weapon abilities.
    /// </summary>
    public IReadOnlyList<WeaponStrategy> UnlockedWeapons => unlockedWeapons;

    /// <summary>
    /// Gets the unlocked movement abilities.
    /// </summary>
    public IReadOnlyList<MovementStrategy> UnlockedMovements => unlockedMovements;

    /// <summary>
    /// Gets the unlocked protection abilities.
    /// </summary>
    public IReadOnlyList<ProtectionStrategy> UnlockedProtections => unlockedProtections;

    /// <summary>
    /// Gets the currently selected weapon.
    /// </summary>
    public WeaponStrategy SelectedWeapon => selectedWeapon;

    /// <summary>
    /// Gets the currently selected movement ability.
    /// </summary>
    public MovementStrategy SelectedMovement => selectedMovement;

    /// <summary>
    /// Gets the currently selected protection ability.
    /// </summary>
    public ProtectionStrategy SelectedProtection => selectedProtection;


    /// <summary>
    /// Initializes the player's abilities at the start of the game. 
    /// Sets the initial weapon, movement, and protection strategies.
    /// </summary>
    private void Start()
    {
        if (initialWeapon != null)
        {
            unlockedWeapons.Add(initialWeapon);
            selectedWeapon = initialWeapon;
            weaponController.SetWeapon(initialWeapon);
        }

        if (initialMovement != null)
        {
            unlockedMovements.Add(initialMovement);
            selectedMovement = initialMovement;
            playerController.SetMovement(initialMovement);
        }

        if (initialProtection != null)
        {
            unlockedProtections.Add(initialProtection);
            selectedProtection = initialProtection;
            playerHealth.SetProtection(initialProtection);
        }
    }

    /// <summary>
    /// Unlocks a weapon ability.
    /// </summary>
    /// <param name="weapon">The weapon to unlock.</param>
    /// <returns>True if the weapon was successfully unlocked.</returns>
    public bool UnlockWeapon(WeaponStrategy weapon)
    {
        if (weapon == null)
            return false; // Return false if the weapon is null.

        if (unlockedWeapons.Contains(weapon))
            return false; // Return false if the weapon is already unlocked.

        unlockedWeapons.Add(weapon); // Add the weapon to the list of unlocked weapons.

        return true; // Return true to indicate the weapon was successfully unlocked.
    }

    /// <summary>
    /// Unlocks a movement ability.
    /// </summary>
    /// <param name="movement">The movement ability to unlock.</param>
    /// <returns>True if the ability was successfully unlocked.</returns>
    public bool UnlockMovement(MovementStrategy movement)
    {
        if (movement == null)
            return false; // Return false if the movement ability is null.

        if (unlockedMovements.Contains(movement))
            return false; // Return false if the movement ability is already unlocked.

        unlockedMovements.Add(movement); // Add the movement ability to the list of unlocked movements.

        return true; // Return true to indicate the movement ability was successfully unlocked.
    }

    /// <summary>
    /// Unlocks a protection ability.
    /// </summary>
    /// <param name="protection">The protection ability to unlock.</param>
    /// <returns>True if the ability was successfully unlocked.</returns>
    public bool UnlockProtection(ProtectionStrategy protection)
    {
        if (protection == null)
            return false; // Return false if the protection ability is null.

        if (unlockedProtections.Contains(protection))
            return false; // Return false if the protection ability is already unlocked.

        unlockedProtections.Add(protection); // Add the protection ability to the list of unlocked protections.

        return true; // Return true to indicate the protection ability was successfully unlocked.
    }

    /// <summary>
    /// Selects an unlocked weapon ability.
    /// </summary>
    /// <param name="weapon">The weapon to activate.</param>
    /// <returns>True if the weapon was successfully selected.</returns>
    public bool SelectWeapon(WeaponStrategy weapon)
    {
        if (weapon == null)
            return false; // Return false if the weapon is null.

        if (!unlockedWeapons.Contains(weapon))
            return false; // Return false if the weapon is not unlocked.

        weaponController.SetWeapon(weapon); // Set the selected weapon as the active weapon in the WeaponController.
        selectedWeapon = weapon; // Update the currently selected weapon.

        return true; // Return true to indicate the weapon was successfully selected.
    }

    /// <summary>
    /// Selects an unlocked movement ability.
    /// </summary>
    /// <param name="movement">The movement ability to activate.</param>
    /// <returns>True if the ability was successfully selected.</returns>
    public bool SelectMovement(MovementStrategy movement)
    {
        if (movement == null)
            return false; // Return false if the movement ability is null.

        if (!unlockedMovements.Contains(movement))
            return false; // Return false if the movement ability is not unlocked.

        playerController.SetMovement(movement); // Set the selected movement ability as the active movement in the PlayerController.
        selectedMovement = movement; // Update the currently selected movement ability.

        return true; // Return true to indicate the movement ability was successfully selected.
    }

    /// <summary>
    /// Selects an unlocked protection ability.
    /// </summary>
    /// <param name="protection">The protection ability to activate.</param>
    /// <returns>True if the ability was successfully selected.</returns>
    public bool SelectProtection(ProtectionStrategy protection)
    {
        if (protection == null)
            return false; // Return false if the protection ability is null.

        if (!unlockedProtections.Contains(protection))
            return false; // Return false if the protection ability is not unlocked.

        playerHealth.SetProtection(protection); // Set the selected protection ability as the active protection in the PlayerHealth.
        selectedProtection = protection; // Update the currently selected protection ability.
        
        return true; // Return true to indicate the protection ability was successfully selected.
    }
}
