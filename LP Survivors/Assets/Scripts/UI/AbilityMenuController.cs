using UnityEngine;

/// <summary>
/// Controls the ability menu UI and handles player interactions with it.
/// </summary>
public class AbilityMenuController : MonoBehaviour
{
    [Header("Menu Settings")]
    [SerializeField] private GameObject menuPanel; // Reference to the ability menu GameObject.

    private bool isMenuOpen; // Flag to track the menu's open/closed state.

    private void Start()
    {
        menuPanel.SetActive(false); // Ensure the menu is closed at the start of the game.
        isMenuOpen = false; // Initialize the menu state to closed.
    }
}
