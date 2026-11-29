using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelSelectionManager : MonoBehaviour
{
    [Header("Buttons")]
    public Button btnBack;
    public List<Button> levelButtons; // Assign level buttons in the Inspector

    [Header("Locked/Unlocked Sprites")]
    public Sprite lockedSprite; // Assign a locked sprite in the Inspector
    public Sprite[] unlockedSprites; // Assign unlocked sprites for each level in the Inspector

    private string homeScreenSceneName = "HomeScreen";

    [SerializeField] public AudioSource tapSound; // Tap sound effect AudioSource

    void Start()
    {
        if (btnBack != null)
            btnBack.onClick.AddListener(() => StartCoroutine(PlayTapSoundAndExecute(BackToHome)));

        SetupLevelButtons();
    }

    private void SetupLevelButtons()
    {
        if (levelButtons == null) return;
        for (int i = 0; i < levelButtons.Count; i++)
        {
            if (levelButtons[i] == null) continue;
            int levelNumber = i + 1; // Level numbers start from 1
            string levelKey = $"Level{levelNumber}Unlocked";

            bool isUnlocked = PlayerPrefs.GetInt(levelKey, levelNumber == 1 ? 1 : 0) == 1;

            // Set button interactivity and appearance
            if (isUnlocked)
            {
                levelButtons[i].interactable = true;
                if (unlockedSprites != null && unlockedSprites.Length > i && unlockedSprites[i] != null)
                {
                    Image img = levelButtons[i].GetComponent<Image>();
                    if (img != null) img.sprite = unlockedSprites[i];
                }
                levelButtons[i].onClick.AddListener(() => StartCoroutine(PlayTapSoundAndExecute(() => LoadLevel(levelNumber))));
            }
            else
            {
                levelButtons[i].interactable = false;
                if (lockedSprite != null)
                {
                    Image img = levelButtons[i].GetComponent<Image>();
                    if (img != null) img.sprite = lockedSprite;
                }
            }
        }
    }

    private void LoadLevel(int levelNumber)
    {
        string sceneName = $"Level {levelNumber}"; // Ensure your scenes are named as "Level X"
        if (Application.CanStreamedLevelBeLoaded(sceneName))
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.LogWarning($"Scene '{sceneName}' is not in build settings.");
        }
    }

    private void BackToHome()
    {
        SceneManager.LoadScene(homeScreenSceneName);
    }

    /// <summary>
    /// Coroutine to play the tap sound and then execute the action.
    /// </summary>
    private System.Collections.IEnumerator PlayTapSoundAndExecute(System.Action action)
    {
        if (action == null) yield break;
        if (tapSound != null && tapSound.clip != null)
        {
            // Play the tap sound
            tapSound.Play();

            // Wait for the duration of the sound
            yield return new WaitForSeconds(Mathf.Min(tapSound.clip.length, 1f));

            // Execute the action (button's assigned method)
            action.Invoke();
        }
        else
        {
            Debug.LogWarning("AudioSource is not assigned or clip is missing. Executing action immediately.");
            action.Invoke();
        }
    }
}
