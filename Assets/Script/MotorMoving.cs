using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MotorMoving : MonoBehaviour
{
    public float speed = 2f;
    public Slider progressSlider;

    private float startY;
    private float targetY;
    private bool isLoading;

    private void Start()
    {
        startY = transform.position.y;
        Camera cam = Camera.main;
        if (cam != null)
        {
            targetY = cam.ViewportToWorldPoint(new Vector3(0, 1, cam.nearClipPlane + 1f)).y;
        }
        else
        {
            Debug.LogWarning("MotorMoving: no Main Camera; progress disabled.");
            targetY = startY + 1f;
        }
    }

    private void Update()
    {
        if (isLoading) return;
        transform.Translate(Vector3.up * speed * Time.deltaTime);

        float range = targetY - startY;
        if (range <= Mathf.Epsilon) return;
        float progress = Mathf.Clamp01((transform.position.y - startY) / range);

        if (progressSlider != null)
        {
            progressSlider.value = progress * progressSlider.maxValue;

            // Check if the progress slider has reached its maximum value
            if (progressSlider.value >= progressSlider.maxValue)
            {
                isLoading = true;
                // Load the home screen scene
                SceneManager.LoadScene("HomeScreen");
            }
        }
    }
}
