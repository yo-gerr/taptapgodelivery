using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

// Level intro card: shown on every level load (built at runtime so no scene
// edits are needed). First tap runs a 3-2-1-GO countdown, then riding starts.
// Theme matches HomeScreen/SelectLevel: VT323, white centered text,
// near-black dim, ScreenSpaceOverlay 1920x1080 reference.
public class LevelIntro : MonoBehaviour
{
    private TapBehaviour rider;
    private GameObject root;
    private TextMeshProUGUI promptText;
    private TextMeshProUGUI countdownText;
    private RectTransform promptRect;
    private bool countingDown;
    private bool started;

    private void Awake()
    {
        rider = GetComponent<TapBehaviour>();
        BuildUI();
    }

    private void Update()
    {
        if (started) return;

        // Gentle pulse on the prompt while the card waits.
        if (promptRect != null && !countingDown)
        {
            float s = 1f + 0.1f * Mathf.Sin(Time.unscaledTime * 5f);
            promptRect.localScale = new Vector3(s, s, 1f);
        }

        if (countingDown) return;

        bool tapped = Input.GetMouseButtonDown(0);
#if !UNITY_EDITOR
        if (!tapped && Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            tapped = true;
        }
#endif
        if (tapped)
        {
            countingDown = true;
            StartCoroutine(Countdown());
        }
    }

    public bool IsBlocking()
    {
        return !started;
    }

    private IEnumerator Countdown()
    {
        if (promptText != null) promptText.gameObject.SetActive(false);
        string[] steps = { "3", "2", "1" };
        foreach (string step in steps)
        {
            ShowCountdown(step);
            PlayTick();
            yield return new WaitForSecondsRealtime(0.8f);
        }
        ShowCountdown("GO!");
        PlayTick();
        yield return new WaitForSecondsRealtime(0.5f);

        started = true;
        if (rider != null)
        {
            rider.StartRiding();
        }
        if (root != null)
        {
            root.SetActive(false); // Zero cost after GO.
        }
    }

    private void ShowCountdown(string value)
    {
        if (countdownText == null) return;
        countdownText.gameObject.SetActive(true);
        countdownText.text = value;
    }

    private void PlayTick()
    {
        if (rider != null && rider.tapSound != null && rider.tapSound.clip != null)
        {
            rider.tapSound.Play();
        }
    }

    private void BuildUI()
    {
        root = new GameObject("LevelIntro");
        root.transform.SetParent(transform, false);

        Canvas canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler scaler = root.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        root.AddComponent<GraphicRaycaster>();

        GameObject dimObj = new GameObject("Dim");
        dimObj.transform.SetParent(root.transform, false);
        Image dim = dimObj.AddComponent<Image>();
        dim.color = new Color(0f, 0f, 0f, 0.7f);
        Stretch(dimObj);

        TMP_FontAsset vt323 = Resources.Load<TMP_FontAsset>("Fonts & Materials/VT323-Regular SDF");

        MakeText("Title", vt323, SceneManager.GetActiveScene().name.ToUpper(), 150, FontStyles.Bold, new Vector2(0f, 210f), 1.6f, 5f, 6f);
        promptText = MakeText("Prompt", vt323, "TAP TO RIDE", 84, FontStyles.Bold, new Vector2(0f, -30f), 1.6f, 4f, 3f);
        promptRect = promptText.rectTransform;
        MakeText("Hint", vt323, "TAP anywhere to steer\nTime your arrows - Jump the holes", 46, FontStyles.Normal, new Vector2(0f, -190f), 3.4f, 2f, 1f);
        countdownText = MakeText("Countdown", vt323, "", 170, FontStyles.Bold, Vector2.zero, 1.6f, 5f, 4f);
        countdownText.gameObject.SetActive(false);
    }

    private TextMeshProUGUI MakeText(string name, TMP_FontAsset font, string value, int size, FontStyles style, Vector2 anchoredPos, float heightMult = 1.6f, float outline = 0f, float spacing = 0f)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(root.transform, false);
        TextMeshProUGUI text = obj.AddComponent<TextMeshProUGUI>();
        if (font != null)
        {
            text.font = font;
        }
        text.text = value;
        text.fontSize = size;
        text.fontStyle = style;
        text.color = Color.white;
        text.alignment = TextAlignmentOptions.Center;
        if (spacing != 0f)
        {
            text.characterSpacing = spacing;
        }
        if (outline > 0f)
        {
            Outline ol = obj.AddComponent<Outline>();
            ol.effectColor = Color.black;
            ol.effectDistance = new Vector2(outline, -outline);
            ol.useGraphicAlpha = true;
        }
        RectTransform rect = text.rectTransform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = anchoredPos;
        rect.sizeDelta = new Vector2(1700f, size * heightMult);
        return text;
    }

    private void Stretch(GameObject obj)
    {
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
