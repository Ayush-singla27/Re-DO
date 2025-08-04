using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class NotificationManager : MonoBehaviour
{
    public static NotificationManager Instance { get; private set; }

    public TextMeshProUGUI messageText;
    public float fadeDuration = 0.5f;
    public float displayDuration = 2f;

    private Coroutine currentRoutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (messageText != null)
            SetAlpha(0f);
    }

    public void ShowNotification(string message)
    {
        if (currentRoutine != null)
            StopCoroutine(currentRoutine);

        currentRoutine = StartCoroutine(DisplayNotification(message));
    }

    private IEnumerator DisplayNotification(string message)
    {
        if (messageText == null) yield break;

        messageText.text = message;

        // Fade in
        yield return StartCoroutine(FadeText(0f, 1f, fadeDuration));
        yield return new WaitForSeconds(displayDuration);
        // Fade out
        yield return StartCoroutine(FadeText(1f, 0f, fadeDuration));
    }

    private IEnumerator FadeText(float from, float to, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            float alpha = Mathf.Lerp(from, to, elapsed / duration);
            SetAlpha(alpha);
            elapsed += Time.deltaTime;
            yield return null;
        }
        SetAlpha(to);
    }

    private void SetAlpha(float alpha)
    {
        Color c = messageText.color;
        c.a = alpha;
        messageText.color = c;
    }
}
