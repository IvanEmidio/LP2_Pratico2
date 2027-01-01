using UnityEngine;
using TMPro;

/// <summary>
/// Manages the overall game state.
/// </summary>
public class GameManager : MonoBehaviour
{
    [Header("Game Time")]
    [SerializeField] private TMP_Text timerText; // Reference to the UI Text component that displays the elapsed game time.
    [SerializeField] private float gameDuration = 300f; // Total duration of the game in seconds (5 minutes).

    private float remainingTime; // Remaining time in the game.
    private bool GameEnded; // Flag to indicate if the game has ended.

    /// <summary>
    /// Initializes the game timer and sets the remaining time to the total game duration.
    /// </summary>
    private void Start()
    {
        remainingTime = gameDuration; // Initialize the remaining time to the total game duration.
        UpdateTimerDisplay();
    }

    /// <summary>
    /// Updates the game timer each frame, counting down from the total game duration.
    /// </summary>
    private void Update()
    {
        if (GameEnded)
            return; // If the game has ended, do not update the timer.

        if(remainingTime > 0f)
        {
            remainingTime -= Time.deltaTime; // Decrease the remaining time based on the time elapsed since the last frame.

            if(remainingTime <= 0f)
            {
                remainingTime = 0f; // Ensure the remaining time does not go below zero.
                EndGame(); // Trigger the end of the game when time runs out.
            }

            UpdateTimerDisplay(); // Update the timer display each frame.
        }
    }

    /// <summary>
    /// Handles the end of the game, stopping gameplay and displaying the final state.
    /// </summary>
    private void UpdateTimerDisplay()
    {
        int totalSeconds = Mathf.CeilToInt(remainingTime); // Round up to the nearest whole second.
        int minutes = totalSeconds / 60; // Calculate the number of minutes.
        int seconds = totalSeconds % 60; // Calculate the remaining seconds.

        timerText.text = $"{minutes:00}:{seconds:00}"; // Update the timer text in MM:SS format.
    }


    private void EndGame()
    {
        GameEnded = true; // Set the game ended flag to true.
        Time.timeScale = 0f; // Pause the game by setting the time scale to zero.

        Debug.Log("You survived! Victory!"); // Log a message indicating the game has ended.
    }
}
