using UnityEngine;

/// <summary>
/// Makes the camera smoothly follow the player while staying inside the arena.
/// </summary>
public class CameraFollow : MonoBehaviour
{
    [Header("Target Settings")]
    [SerializeField] private Transform target; // The target (player) that the camera will follow

    [Header("Camera Settings")]
    [SerializeField] private float smoothSpeed = 5f; // The speed at which the camera follows the target

    /// Boundaries for the camera's movement within the arena
    [Header("Arena Boundaries")]
    [SerializeField] private float minX = -20f;
    [SerializeField] private float maxX = 20f;
    [SerializeField] private float minY = -20f;
    [SerializeField] private float maxY = 20f;

    private Camera followCamera;

    /// <summary>
    /// Gets the camera component attached to this object.
    /// </summary>
    private void Awake()
    {
        followCamera = GetComponent<Camera>();
    }

    /// <summary>
    /// Updates the camera position to follow the target without showing outside the arena.
    /// </summary>
    private void LateUpdate()
    {
        if (target == null || followCamera == null)
        {
            return;
        }

        float cameraHeight = followCamera.orthographicSize; // Half of the camera's height in world units
        float cameraWidth = cameraHeight * followCamera.aspect; // Half of the camera's width in world units

        float cameraMinX = minX + cameraWidth;
        float cameraMaxX = maxX - cameraWidth;

        float cameraMinY = minY + cameraHeight;
        float cameraMaxY = maxY - cameraHeight;

        // Calculate the target position for the camera based on the player's position
        Vector3 targetPosition = new Vector3(
            target.position.x,
            target.position.y,
            transform.position.z
        );

        // Clamp the target position to ensure the camera stays within the arena boundaries
        targetPosition.x = Mathf.Clamp(targetPosition.x, cameraMinX, cameraMaxX);
        targetPosition.y = Mathf.Clamp(targetPosition.y, cameraMinY, cameraMaxY);

        // Smoothly interpolate the camera's position towards the target position
        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            smoothSpeed * Time.deltaTime
        );
    }
}