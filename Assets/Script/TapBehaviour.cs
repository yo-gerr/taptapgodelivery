using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement; // Import the SceneManagement namespace for scene control

public class TapBehaviour : MonoBehaviour
{
    public float speed;            // Speed of the player�s forward movement
    public float turnAngle = 90f;  // Angle for turns based on direction tags
    public float jumpHeight = 2f;  // Height of the jump
    public float jumpDuration = 0.5f; // Duration of the jump
    private float currentTurnAngle = 0f; // Tracks the current rotation angle for turning
    private bool hasEnteredTrigger = false; // True once any direction trigger has been passed
    private float preFirstAngle = 0f; // Tap angle before the first arrow: nearest trigger to spawn
    private string preFirstDir = ""; // Direction tag of the nearest trigger to spawn
    private bool isCrash = false;  // Tracks if the player is dead
    private bool isJumping = false; // Tracks if the player is currently jumping
    private bool isReadyToJump = false; // Tracks if the player is ready to jump
    private string lastTurnDirection = ""; // Tracks the last turn direction
    private bool rideStarted = false; // Set by LevelIntro at GO: rider waits for ready + countdown
    public GameObject hole; // Reference to the hole game object
    public Animator animator;      // Reference to the Animator component
    private bool isSuccess = false; // Tracks if the player has reached the finish
    public CameraFollow cameraFollow; // Reference to the CameraFollow component
    public GameObject parcelDelivered; // Reference to the package delivered prefab animation
    [SerializeField] public AudioSource crashSound;  // Background crash audio source
    [SerializeField] public AudioSource deliveredSound;  // Background delivered audio source
    [SerializeField] public AudioSource tapSound;  // Background tap audio source
    [SerializeField] public AudioSource jumpSound;  // Background jump audio source

    private void Start()
    {
        ResolvePreFirstAngle();
        if (GetComponent<LevelIntro>() == null)
        {
            gameObject.AddComponent<LevelIntro>();
        }
        ReportLevel(SceneManager.GetActiveScene().name);
    }

    // Website HUD bridge (WebGL only; Editor-safe no-ops). The .jslib plugin
    // forwards these to window.TapTapGoHud on the page, if defined.
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void TapTapGoLevel(string levelName);
    [DllImport("__Internal")]
    private static extern void TapTapGoCrash();
    [DllImport("__Internal")]
    private static extern void TapTapGoWin();
#endif

    private void ReportLevel(string levelName)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        try { TapTapGoLevel(levelName); } catch { }
#endif
    }

    private void ReportCrash()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        try { TapTapGoCrash(); } catch { }
#endif
    }

    private void ReportWin()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        try { TapTapGoWin(); } catch { }
#endif
    }

    // Called by LevelIntro when the countdown reaches GO.
    public void StartRiding()
    {
        rideStarted = true;
    }

    // Free-turn design: taps before the first arrow use the nearest arrow to
    // spawn. Zones stay necessary: each entry advances to that arrow's angle.
    private void ResolvePreFirstAngle()
    {
        Collider2D[] zones = FindObjectsByType<Collider2D>();
        Collider2D nearest = null;
        float nearestSq = float.MaxValue;
        Vector3 spawn = transform.position;
        foreach (Collider2D zone in zones)
        {
            if (zone == null || !zone.isTrigger) continue;
            string dir = DirectionOf(zone);
            if (dir == "") continue;
            float sq = (zone.transform.position - spawn).sqrMagnitude;
            if (sq < nearestSq)
            {
                nearestSq = sq;
                nearest = zone;
            }
        }
        if (nearest == null)
        {
            preFirstDir = "";
            preFirstAngle = 0f;
            return;
        }
        preFirstDir = DirectionOf(nearest);
        preFirstAngle = AngleFor(preFirstDir, 0f);
    }

    private string DirectionOf(Collider2D zone)
    {
        if (zone.CompareTag("Left")) return "Left";
        if (zone.CompareTag("Right")) return "Right";
        if (zone.CompareTag("Up")) return "Up";
        if (zone.CompareTag("Down")) return "Down";
        return "";
    }

    private float AngleFor(string dir, float fromAngle)
    {
        if (dir == "Left") return turnAngle;
        if (dir == "Right") return -turnAngle;
        if (dir == "Up") return (fromAngle == turnAngle) ? -turnAngle : turnAngle;
        if (dir == "Down") return (fromAngle == turnAngle) ? turnAngle : -turnAngle;
        return 0f;
    }

    // Upcoming-arrow rule: pre-first taps use the nearest-to-spawn arrow,
    // later taps use the last-entered arrow. Taps are always allowed.
    private float ResolveTurnAngle()
    {
        if (!hasEnteredTrigger)
        {
            return preFirstAngle;
        }
        return currentTurnAngle;
    }

    private void Update()
    {
        if (isCrash || isSuccess) return; // Stop updates if dead or finished 
        if (!rideStarted) return; // Rider waits for the intro card + countdown

        // Move the player forward automatically at a constant speed
        transform.Translate(Vector3.up * speed * Time.deltaTime);

        // Detect user tap/click for turning or preparing to jump.
        // Mouse covers desktop browsers; touch covers mobile browsers (WebGL).
        bool tapped = Input.GetMouseButtonDown(0);
#if !UNITY_EDITOR
        if (!tapped && Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            tapped = true;
        }
#endif
        if (tapped)
        {
            // Ignore taps on UI so overlay buttons don't turn the player.
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }
            if (isJumping) return;
            if (isReadyToJump)
            {
                // Play the tap sound effect
                StartCoroutine(PlayDelayedSound(tapSound, 0f));
                StartCoroutine(Jump());
            }
            else
            {
                // Free turning: taps work anywhere, steering toward the upcoming arrow.
                float angle = ResolveTurnAngle();
                // Play the tap sound effect
                StartCoroutine(PlayDelayedSound(tapSound, 0f));
                Turn(angle); // Call the Turn method with the upcoming arrow angle

                // Handle the camera rotation
                if (cameraFollow != null) 
                { 
                    cameraFollow.HandlePlayerTap(); 
                }
            }
        }
    }

    void Turn(float angle)
    {
        // Rotate the player by the specified angle around the Z-axis
        transform.Rotate(0, 0, angle);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isCrash) return; // Prevent additional actions if already dead
        if (!rideStarted) return; // Ignore spawn overlaps during the intro card

        // Determine the turn angle based on the tag of the collider the player has entered.
        // Zones advance progress: later taps use the last-entered arrow.
        if (other.CompareTag("Left"))
        {
            currentTurnAngle = turnAngle; // Set turn angle to turn left
            lastTurnDirection = "Left"; // Set last turn direction to left
            hasEnteredTrigger = true;
        }
        else if (other.CompareTag("Right"))
        {
            currentTurnAngle = -turnAngle; // Set turn angle to turn right
            lastTurnDirection = "Right"; // Set last turn direction to right
            hasEnteredTrigger = true;
        }
        else if (other.CompareTag("Up"))
        {
            currentTurnAngle = (currentTurnAngle == turnAngle) ? -turnAngle : turnAngle;
            lastTurnDirection = "Up"; // Set last turn direction to up
            hasEnteredTrigger = true;
        }
        else if (other.CompareTag("Down"))
        {
            currentTurnAngle = (currentTurnAngle == turnAngle) ? turnAngle : -turnAngle;
            lastTurnDirection = "Down"; // Set last turn direction to down
            hasEnteredTrigger = true;
        }
        else if (other.CompareTag("Jump"))
        {
            isReadyToJump = true; // Enable jump readiness
        }
        else if (other.CompareTag("GameOver"))
        {
            Die(); // Trigger the death animation and restart logic
        }
        else if (other.CompareTag("Finish"))
        {
            Finish();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Jump"))
        {
            isReadyToJump = false; // Leaving the jump zone cancels jump readiness
        }
    }

    void Finish()
    {
        isSuccess = true;
        ReportWin();

        // Upright celebration: ease rider to the north victory pose and level
        // the camera before the parcel effect (3s) and transition (9s).
        StartCoroutine(StraightenRider(0.8f));
        if (cameraFollow != null)
        {
            cameraFollow.ResetView(0.8f);
        }

        if (animator != null)
        {
            // Play the success animation
            animator.SetBool("isSuccess", isSuccess);

            // Start the coroutine to wait and then activate the parcelDelivered effect
            StartCoroutine(ActivateDeliveredEffectAfterDelay());
        }

        // Stop all currently playing sounds by stopping all AudioSources
        // Parameterless FindObjectsByType is the current Unity 6 API (no sorting, excludes inactive).
        AudioSource[] audioSources = FindObjectsByType<AudioSource>();
        foreach (AudioSource source in audioSources)
        {
            source.Stop();
        }

        // Play the delivered sound effect with a 1-second delay
        StartCoroutine(PlayDelayedSound(deliveredSound, 0.8f));

        // Unlock the next level in PlayerPrefs
        string currentSceneName = SceneManager.GetActiveScene().name;

        // Extract the level number from the scene name (assuming "Level X" format)
        string[] nameParts = currentSceneName.Split(' ');
        if (nameParts.Length > 1 && int.TryParse(nameParts[1], out int currentLevelNumber))
        {
            int nextLevelNumber = currentLevelNumber + 1;
            string nextLevelKey = $"Level{nextLevelNumber}Unlocked";

            // Unlock the next level
            PlayerPrefs.SetInt(nextLevelKey, 1);
            PlayerPrefs.SetString("LastLevel", $"Level {currentLevelNumber}"); // Save the current level as the last played level
            PlayerPrefs.Save();

            Debug.Log($"Level {currentLevelNumber} finished! Level {nextLevelNumber} unlocked.");
        }
        else
        {
            Debug.LogError("Failed to parse level number from scene name.");
        }

        // Start the coroutine to wait for the animation to finish before transitioning
        StartCoroutine(WaitForSuccessAnimation());
    }

    // Eases the rider to the north (0°) victory pose via the shortest arc.
    // Runs inside the win wait, guarded by isSuccess (no new turn inputs).
    IEnumerator StraightenRider(float duration)
    {
        float start = transform.eulerAngles.z;
        float delta = Mathf.DeltaAngle(start, 0f);
        if (Mathf.Abs(delta) < 0.5f)
        {
            transform.rotation = Quaternion.identity;
            yield break;
        }
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float z = start + delta * Mathf.Clamp01(elapsed / duration);
            transform.rotation = Quaternion.Euler(0f, 0f, z);
            yield return null;
        }
        transform.rotation = Quaternion.identity;
    }

    IEnumerator ActivateDeliveredEffectAfterDelay()
    {
        yield return new WaitForSeconds(3); // Wait for 3 seconds

        // Activate the delivered effect
        if (parcelDelivered != null)
        {
            parcelDelivered.SetActive(true);
            Debug.Log("Parcel delivered effect activated.");
        }
        else
        {
            Debug.LogError("parcelDelivered is not assigned in the Inspector.");
        }
    }

    IEnumerator WaitForSuccessAnimation()
    {
        yield return new WaitForSeconds(9); // Wait for 10 seconds

        string currentSceneName = SceneManager.GetActiveScene().name; // Get the current scene name
        if (currentSceneName == "Level 10")
        {
            SceneManager.LoadScene("SelectLevel"); // Load the level selection screen
        } else
        {
            SceneManager.LoadScene("WinInterface"); // Load the win interface
        }
    }

    void Die()
    {
        isCrash = true; // Mark the player as dead
        ReportCrash();
        if (animator != null)
        {
            animator.SetBool("isCrash", isCrash); // Play the death animation
        }

        // Stop all currently playing sounds by stopping all AudioSources
        AudioSource[] audioSources = FindObjectsByType<AudioSource>();
        foreach (AudioSource source in audioSources)
        {
            source.Stop();
        }

        // Play the crash sound effect with a 1-second delay
        StartCoroutine(PlayDelayedSound(crashSound, 0.5f));

        // Save the current scene name in PlayerPrefs
        string currentSceneName = SceneManager.GetActiveScene().name;
        PlayerPrefs.SetString("LastLevel", currentSceneName);
        PlayerPrefs.Save();

        StartCoroutine(GoToTryAgain(2.85f)); // Go to the TryAgain scene after a delay
    }

    IEnumerator GoToTryAgain(float delay)
    {
        yield return new WaitForSeconds(delay); // Wait for the delay
        SaveLastLevel();
        SceneManager.LoadScene("TryAgain"); // Load the TryAgain scene
    }

    IEnumerator Jump()
    {
        isJumping = true;
        isReadyToJump = false; // Reset jump readiness

        BoxCollider2D hc = hole != null ? hole.GetComponent<BoxCollider2D>() : null;
        BoxCollider2D bc = GetComponent<BoxCollider2D>();
        if (bc != null && hc != null)
        {
            bc.enabled = false;
            hc.enabled = false;
        }

        // Play jump animation
        if (animator != null)
        {
            animator.SetBool("isJumping", isJumping);
        }

        // Play the tap sound effect
        StartCoroutine(PlayDelayedSound(jumpSound, 0f));

        // Move the player up
        float elapsedTime = 0;
        Vector3 initialPosition = transform.position;
        Vector3 targetPosition = Vector3.zero;

        // Determine jump direction based on last turn direction
        if (lastTurnDirection == "Right")
            targetPosition = initialPosition + new Vector3(jumpHeight, 0, 0);
        else if (lastTurnDirection == "Left")
            targetPosition = initialPosition + new Vector3(-jumpHeight, 0, 0);
        else if (lastTurnDirection == "Up")
            targetPosition = initialPosition + new Vector3(0, jumpHeight, 0);
        else if (lastTurnDirection == "Down")
            targetPosition = initialPosition + new Vector3(0, -jumpHeight, 0);


        while (elapsedTime < jumpDuration)
        {
            transform.position = Vector3.Lerp(initialPosition, targetPosition, (elapsedTime / jumpDuration));
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // Move the player back down
        elapsedTime = 0;
        initialPosition = transform.position;
        // Determine jump direction based on last turn direction
        if (lastTurnDirection == "Right")
            targetPosition = initialPosition + new Vector3(jumpHeight, 0, 0);
        else if (lastTurnDirection == "Left")
            targetPosition = initialPosition + new Vector3(-jumpHeight, 0, 0);
        else if (lastTurnDirection == "Up")
            targetPosition = initialPosition + new Vector3(0, jumpHeight, 0);
        else if (lastTurnDirection == "Down")
            targetPosition = initialPosition + new Vector3(0, -jumpHeight, 0);

        while (elapsedTime < jumpDuration)
        {
            transform.position = Vector3.Lerp(initialPosition, targetPosition, (elapsedTime / jumpDuration));
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        isJumping = false;

        if (animator != null)
        {
            animator.SetBool("isJumping", isJumping);
        }

        if (bc != null && hc != null)
        {
            bc.enabled = true;
            hc.enabled = true;
        }
    }
    void SaveLastLevel()
    {
        string currentSceneName = SceneManager.GetActiveScene().name;
        PlayerPrefs.SetString("LastLevel", currentSceneName);
        PlayerPrefs.Save();
    }

    // Called from the website toolbar via SendMessage("Player", "RestartLevel").
    // Reloads the active scene; the intro card shows again (consistent start).
    public void RestartLevel()
    {
        SaveLastLevel();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Coroutine to play sound with a delay
    IEnumerator PlayDelayedSound(AudioSource audioSource, float delay)
    {
        yield return new WaitForSeconds(delay);

        if (audioSource != null && audioSource.clip != null)
        {
            audioSource.Play();
            Debug.Log($"Playing sound: {audioSource.clip.name}");
        }
        else
        {
            Debug.LogWarning("AudioSource is not assigned or clip is missing; skipping playback.");
        }
    }
}
