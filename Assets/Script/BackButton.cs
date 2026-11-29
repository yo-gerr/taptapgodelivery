using UnityEngine;
using UnityEngine.SceneManagement;

public class BackButton : MonoBehaviour
{
    [SerializeField] public AudioSource tapSound; // Tap sound effect AudioSource

    private bool isTransitioning;

    public void OnBackButtonClicked()
    {
        if (isTransitioning) return;
        if (tapSound != null && tapSound.clip != null)
        {
            // Play the tap sound
            tapSound.Play();

            // Start the coroutine to delay the scene load
            isTransitioning = true;
            StartCoroutine(LoadHomeScreenAfterSound());
        }
        else
        {
            Debug.LogWarning("AudioSource is not assigned or clip is missing. Loading scene immediately.");
            isTransitioning = true;
            SceneManager.LoadScene("HomeScreen");
        }
    }

    private System.Collections.IEnumerator LoadHomeScreenAfterSound()
    {
        // Wait for the duration of the tap sound
        float delay = tapSound != null && tapSound.clip != null ? Mathf.Min(tapSound.clip.length, 1f) : 0f;
        yield return new WaitForSeconds(delay);

        // Load the HomeScreen scene
        SceneManager.LoadScene("HomeScreen");
    }
}
