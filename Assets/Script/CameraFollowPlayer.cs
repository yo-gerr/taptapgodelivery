using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; // Import the SceneManagement namespace for scene control

public class CameraFollow : MonoBehaviour
{
    public Transform player;      // Reference to the player's Transform
    public Vector3 offset;        // Offset distance between the camera and the player
    public float smoothSpeed = 0.125f; // Speed of the smooth transition

    private List<string> rotationLevels = new List<string> { "Level 2", "Level 6", "Level 7", "Level 10" }; // Levels where rotation is enabled
    private bool canRotate = false;
    private float currentRotationAngle = 30f; // Initial rotation angle
    private bool isResettingView = false;

    private void Start()
    {
        // Initialize rotation to zero
        transform.rotation = Quaternion.identity;

        // Get the current scene name
        string currentSceneName = SceneManager.GetActiveScene().name;

        // Check if the current scene name is in the list of rotation levels
        canRotate = rotationLevels.Contains(currentSceneName);
    }

    private void LateUpdate()
    {
        if (player == null) return;
        // Calculate the desired position of the camera (preserve camera z)
        Vector3 desiredPosition = player.position + offset;
        desiredPosition.z = transform.position.z;

        // Frame-rate independent damping, matched to the original
        // per-frame 0.125 feel at 60fps (rate ~= smoothSpeed * 60 per second).
        float t = 1f - Mathf.Exp(-smoothSpeed * 60f * Time.deltaTime);
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, t);

        // Apply the smoothed position to the camera
        transform.position = smoothedPosition;
    }

    public void HandlePlayerTap()
    {
        if (canRotate)
        {
            RotateCamera();
        }
    }

    public void RotateCamera()
    {
        // Apply the current rotation angle
        transform.rotation = Quaternion.Euler(0, 0, currentRotationAngle);

        // Alternate the rotation angle between 30 and -30
        currentRotationAngle = currentRotationAngle == 30f ? -30f : 30f;
    }

    // Eases the camera back to level for the win moment. Safe to call on any
    // level: near-instant no-op when already upright. Re-entry guarded.
    public void ResetView(float duration = 0.8f)
    {
        if (isResettingView) return;
        if (Quaternion.Angle(transform.rotation, Quaternion.identity) < 0.5f)
        {
            transform.rotation = Quaternion.identity;
            return;
        }
        StartCoroutine(ResetViewRoutine(duration));
    }

    private System.Collections.IEnumerator ResetViewRoutine(float duration)
    {
        isResettingView = true;
        Quaternion from = transform.rotation;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            transform.rotation = Quaternion.Slerp(from, Quaternion.identity, Mathf.Clamp01(elapsed / duration));
            yield return null;
        }
        transform.rotation = Quaternion.identity;
        isResettingView = false;
    }
}
