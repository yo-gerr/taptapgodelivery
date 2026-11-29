using UnityEngine;

// Single page-callable receiver for the website mute button. Bootstraps
// itself once per app session (all scenes, including menus/loading/demo)
// so no scene edits or GameObject-name lookups are needed anywhere.
public class WebAudioHook : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (FindAnyObjectByType<WebAudioHook>() != null) return;
        GameObject go = new GameObject("WebAudioHook");
        DontDestroyOnLoad(go);
        go.AddComponent<WebAudioHook>();
    }

    private void Start()
    {
        WebAudio.Apply();
        WebAudio.Report();
    }

    // Called from play.html via SendMessage("WebAudioHook", "ToggleMute").
    public void ToggleMute()
    {
        WebAudio.ToggleMute();
    }
}
