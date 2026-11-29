using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class Demo : MonoBehaviour
{
    [Header("WebGL note: H.264 MP4 via URL is most reliable in browsers.")]
    public VideoClip demo;          // Assign your video clip in the Inspector
    [Tooltip("WebGL URL to an H.264 .mp4 (StreamingAssets path or https URL)")]
    public string demoUrl = "StreamingAssets/demo-ttd.mp4";
    public VideoPlayer videoPlayer; // Reference to the VideoPlayer component

    void Start()
    {
        if (videoPlayer == null)
        {
            videoPlayer = GetComponent<VideoPlayer>();
            if (videoPlayer == null)
            {
                videoPlayer = gameObject.AddComponent<VideoPlayer>();
            }
        }

        // Configure the VideoPlayer
        videoPlayer.playOnAwake = false;            // Prevent auto-play on Awake
        videoPlayer.isLooping = true;               // Enable looping
#if UNITY_WEBGL && !UNITY_EDITOR
        // WebGL cannot play embedded clips: always use URL here.
        if (!string.IsNullOrEmpty(demoUrl))
        {
            videoPlayer.source = VideoSource.Url;
            videoPlayer.url = demoUrl;
        }
        else if (demo != null)
        {
            Debug.LogWarning("Demo: demoUrl empty on WebGL; falling back to embedded clip (unsupported in browsers).");
            videoPlayer.source = VideoSource.VideoClip;
            videoPlayer.clip = demo;
        }
        else
        {
            Debug.LogWarning("Demo: no VideoClip and no demoUrl; nothing to play on WebGL.");
            return;
        }
#else
        videoPlayer.source = VideoSource.VideoClip;
        if (demo != null)
        {
            videoPlayer.clip = demo;                // Assign the video clip
        }
#endif

        videoPlayer.errorReceived += OnVideoError;

        // Start the coroutine to delay the playback
        StartCoroutine(PlayVideoWithDelay(2f));     // Delay of 2 seconds
    }

    private void OnDestroy()
    {
        if (videoPlayer != null)
        {
            videoPlayer.errorReceived -= OnVideoError;
        }
    }

    private void OnVideoError(VideoPlayer source, string message)
    {
        Debug.LogError($"Demo video error: {message}");
    }

    private IEnumerator PlayVideoWithDelay(float delay)
    {
        yield return new WaitForSeconds(delay);     // Wait for the specified delay
        if (videoPlayer == null) yield break;
        if (videoPlayer.source == VideoSource.VideoClip && videoPlayer.clip == null)
        {
            Debug.LogWarning("Demo: VideoClip is not assigned; returning to level selection.");
            yield return new WaitForSeconds(2f);
            SceneManager.LoadScene("SelectLevel");
            yield break;
        }
        if (videoPlayer.source == VideoSource.Url && string.IsNullOrEmpty(videoPlayer.url))
        {
            Debug.LogWarning("Demo: video URL is empty; returning to level selection.");
            yield return new WaitForSeconds(2f);
            SceneManager.LoadScene("SelectLevel");
            yield break;
        }
        videoPlayer.Play();                         // Start playing the video
        Debug.Log("Video started playing.");

        // Recovery: if the video never starts (codec/host issue), don't leave a black screen.
        float timeout = 10f;
        float elapsed = 0f;
        while (!videoPlayer.isPlaying && elapsed < timeout)
        {
            elapsed += Time.deltaTime;
            yield return null;
        }
        if (!videoPlayer.isPlaying)
        {
            Debug.LogWarning("Demo: video failed to start within timeout; returning to level selection.");
            SceneManager.LoadScene("SelectLevel");
        }
    }
}
