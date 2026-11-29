using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WinTryAgain : MonoBehaviour
{
    public Button btnTryAgain;       // Reference to the Try Again button
    public Button btnNextLevel;     // Reference to the Next Level button
    public Button btnLevelSelection; // Reference to the Level Selection button

    [SerializeField] public AudioSource tapSound; // Tap sound effect AudioSource

    private bool isTransitioning;

    private void Start()
    {
        if (btnTryAgain != null)
        {
            // Attach the TryAgainAction method to the button's click event
            btnTryAgain.onClick.AddListener(() =>
            {
                PlayTapSound();
                StartCoroutine(DelaySceneLoad(() => TryAgainAction()));
            });
        }

        if (btnNextLevel != null)
        {
            // Attach the NextLevelAction method to the button's click event
            btnNextLevel.onClick.AddListener(() =>
            {
                PlayTapSound();
                StartCoroutine(DelaySceneLoad(() => NextLevelAction()));
            });
        }

        if (btnLevelSelection != null)
        {
            // Attach the LevelSelectionAction method to the button's click event
            btnLevelSelection.onClick.AddListener(() =>
            {
                PlayTapSound();
                StartCoroutine(DelaySceneLoad(() => LevelSelectionAction()));
            });
        }
    }

    /// <summary>
    /// Plays the tap sound.
    /// </summary>
    private void PlayTapSound()
    {
        if (tapSound != null && tapSound.clip != null)
        {
            tapSound.Play();
            Debug.Log($"Playing sound: {tapSound.clip.name}");
        }
        else
        {
            Debug.LogError("AudioSource is not assigned or clip is missing.");
        }
    }

    /// <summary>
    /// Delays the scene load to allow the sound to play.
    /// </summary>
    private System.Collections.IEnumerator DelaySceneLoad(System.Action action)
    {
        if (isTransitioning) yield break;
        if (action == null) yield break;
        isTransitioning = true;
        yield return new WaitForSeconds(GetTapDelay());
        action.Invoke();
    }

    /// <summary>
    /// Method to handle the "Try Again" button click.
    /// Reloads the last played level.
    /// </summary>
    public void TryAgainAction()
    {
        string lastLevel = PlayerPrefs.GetString("LastLevel", "Level 1"); // Default to Level 1 if no level is saved
        Debug.Log($"Reloading level: {lastLevel}");
        if (Application.CanStreamedLevelBeLoaded(lastLevel))
        {
            SceneManager.LoadScene(lastLevel);
        }
        else
        {
            Debug.LogWarning($"Level '{lastLevel}' not found; loading Level 1 instead.");
            SceneManager.LoadScene("Level 1");
        }
    }

    /// <summary>
    /// Method to handle the "Next Level" button click.
    /// Loads the next level based on the current scene's level.
    /// </summary>
    public void NextLevelAction()
    {
        string lastPlayedLevel = PlayerPrefs.GetString("LastLevel", "Level 1"); // Default to "Level 1" if no level is saved
        string[] levelParts = lastPlayedLevel.Split(' ');

        if (levelParts.Length > 1 && int.TryParse(levelParts[1], out int lastLevelNumber))
        {
            int nextLevelNumber = lastLevelNumber + 1;
            if (nextLevelNumber > 10)
            {
                Debug.Log("Already at final level; returning to level selection.");
                SceneManager.LoadScene("SelectLevel");
                return;
            }
            string nextLevelName = $"Level {nextLevelNumber}";
            string nextLevelKey = $"Level{nextLevelNumber}Unlocked";

            // Check if the next level is unlocked
            if (PlayerPrefs.GetInt(nextLevelKey, 0) == 1 && Application.CanStreamedLevelBeLoaded(nextLevelName))
            {
                Debug.Log($"Loading next level: {nextLevelName}");
                SceneManager.LoadScene(nextLevelName);
            }
            else
            {
                Debug.LogWarning($"Next level '{nextLevelName}' is not unlocked yet.");
            }
        }
        else
        {
            Debug.LogWarning($"Last played level '{lastPlayedLevel}' does not follow the expected 'Level X' format.");
        }
    }

    /// <summary>
    /// Method to handle the "Level Selection" button click.
    /// Takes the player to the level selection screen.
    /// </summary>
    public void LevelSelectionAction()
    {
        Debug.Log("Going to Level Selection scene.");
        SceneManager.LoadScene("SelectLevel");
    }

    private float GetTapDelay()
    {
        if (tapSound != null && tapSound.clip != null)
        {
            return Mathf.Min(tapSound.clip.length, 1f);
        }
        return 0f;
    }
}
