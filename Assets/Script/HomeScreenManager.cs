using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class HomeScreenManager : MonoBehaviour
{
    [Header("Buttons")]
    public Button btnLevelSelection; // Button to go to Level Selection scene
    public Button btnDemo; // Button to play a Demo Video scene
    public Button btnYes; // Button to exit the application
    public Button btnExit;

    [Header("Scene Names")]
    private string levelSelectionSceneName = "SelectLevel"; // Replace with your Level Selection scene name
    private string demoSceneName = "DemoVideo"; // Replace with your Demo Video scene name
    [SerializeField] public AudioSource tapSound;  // Tap sound effect AudioSource

    public GameObject exitOptions;

    private bool isTransitioning = false; // Prevents multiple transitions
    private bool lastExitState;

    void Start()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        // Application.Quit() is a no-op in browsers: hide exit UI on WebGL.
        if (btnExit != null) btnExit.gameObject.SetActive(false);
        if (btnYes != null) btnYes.gameObject.SetActive(false);
        if (exitOptions != null) exitOptions.SetActive(false);
#endif
        // Attach click listeners
        if (btnLevelSelection != null)
        {
            btnLevelSelection.onClick.AddListener(() =>
            {
                PlayTapSound();
                StartCoroutine(LoadSceneWithDelay(levelSelectionSceneName));
            });
        }

        if (btnDemo != null)
        {
            btnDemo.onClick.AddListener(() =>
            {
                PlayTapSound();
                StartCoroutine(LoadSceneWithDelay(demoSceneName));
            });
        }

        if (btnYes != null)
        {
            btnYes.onClick.AddListener(() =>
            {
                PlayTapSound();
                StartCoroutine(QuitApplicationWithDelay());
            });
        }

        lastExitState = exitOptions != null && exitOptions.activeSelf;
        ApplyButtonState(lastExitState);
    }

    private void ApplyButtonState(bool showExit)
    {
        if (btnLevelSelection != null) btnLevelSelection.interactable = !showExit;
        if (btnDemo != null) btnDemo.interactable = !showExit;
        if (btnExit != null) btnExit.interactable = !showExit;
    }

    private void Update()
    {
        if (exitOptions == null) return;
        bool showExit = exitOptions.activeSelf;
        if (showExit == lastExitState) return;
        lastExitState = showExit;
        ApplyButtonState(showExit);
    }

    public void PlayTapSound()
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

    private IEnumerator LoadSceneWithDelay(string sceneName)
    {
        if (isTransitioning) yield break; // Prevent multiple triggers
        isTransitioning = true;

        yield return new WaitForSeconds(GetTapDelay());

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogWarning($"Scene '{sceneName}' is not in build settings.");
            isTransitioning = false;
            yield break;
        }
        SceneManager.LoadScene(sceneName);
        Debug.Log($"Loading scene: {sceneName}");
    }

    private IEnumerator QuitApplicationWithDelay()
    {
        if (isTransitioning) yield break; // Prevent multiple triggers
        isTransitioning = true;

        yield return new WaitForSeconds(GetTapDelay());
        Debug.Log("Quitting application...");
#if UNITY_WEBGL && !UNITY_EDITOR
        Debug.Log("Quit requested on WebGL: ignored (browsers do not allow Application.Quit).");
        isTransitioning = false;
        yield break;
#else
        Application.Quit();
#endif
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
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
