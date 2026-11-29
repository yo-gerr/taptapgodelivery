using UnityEngine;

// Global mute switch: persisted in PlayerPrefs, applied through
// AudioListener.pause so it covers every scene (levels, menus, loading,
// demo) with no per-scene wiring. State is pushed to the website HUD.
public static class WebAudio
{
    private const string MuteKey = "Muted";

#if UNITY_WEBGL && !UNITY_EDITOR
    [System.Runtime.InteropServices.DllImport("__Internal")]
    private static extern void TapTapGoMuted(int muted);
#endif

    public static bool IsMuted()
    {
        return PlayerPrefs.GetInt(MuteKey, 0) == 1;
    }

    public static void SetMuted(bool muted)
    {
        PlayerPrefs.SetInt(MuteKey, muted ? 1 : 0);
        PlayerPrefs.Save();
        Apply();
        Report();
    }

    public static void ToggleMute()
    {
        SetMuted(!IsMuted());
    }

    public static void Apply()
    {
        AudioListener.pause = IsMuted();
    }

    public static void Report()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        try { TapTapGoMuted(IsMuted() ? 1 : 0); } catch { }
#endif
    }
}
