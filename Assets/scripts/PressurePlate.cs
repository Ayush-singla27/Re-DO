using UnityEngine;
using System.Collections;

public class PressurePlate : MonoBehaviour
{
    public float pressDepth = 0.15f;
    public GameObject door;
    public float doorRiseHeight = 2f;
    public float doorMoveSpeed = 2f;
    public float fadeDuration = 1f;

    private Vector3 plateOriginalPosition;
    private Vector3 doorOriginalPosition;
    private bool isPressed = false;
    private Coroutine doorCoroutine;
    private Coroutine fadeCoroutine;
    private Renderer doorRenderer;
    private Color originalColor;

    private void Start()
    {
        plateOriginalPosition = transform.position;

        if (door != null)
        {
            doorOriginalPosition = door.transform.position;
            doorRenderer = door.GetComponent<Renderer>();
            if (doorRenderer != null)
                originalColor = doorRenderer.material.color;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isPressed) return;

        transform.position = plateOriginalPosition - new Vector3(0, pressDepth, 0);
        isPressed = true;

        if (door != null)
        {
            if (doorCoroutine != null) StopCoroutine(doorCoroutine);
            if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
            doorCoroutine = StartCoroutine(RaiseDoorThenFadeOut());
        }
    }

    private void OnTriggerExit(Collider other)
    {
        transform.position = plateOriginalPosition;
        if (!isPressed) return;
        isPressed = false;

        if (door != null)
        {
            if (doorCoroutine != null) StopCoroutine(doorCoroutine);
            if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
            door.SetActive(true);
            SetDoorAlpha(0f);
            doorCoroutine = StartCoroutine(LowerDoor());
            fadeCoroutine = StartCoroutine(FadeDoorToAlpha(1f));
        }
    }

    private IEnumerator RaiseDoorThenFadeOut()
    {
        GameActionLock.Instance.Lock();
        Vector3 startPos = door.transform.position;
        Vector3 endPos = doorOriginalPosition + Vector3.up * doorRiseHeight;

        float elapsed = 0f;

        Color startColor = doorRenderer.material.color;
        Color endColor = new Color(startColor.r, startColor.g, startColor.b, 0f);

        while (elapsed < 1f)
        {
            float t = elapsed;

            // Move door up
            door.transform.position = Vector3.Lerp(startPos, endPos, t);

            // Fade door out
            if (doorRenderer != null)
                doorRenderer.material.color = Color.Lerp(startColor, endColor, t);

            elapsed += Time.deltaTime * doorMoveSpeed;
            yield return null;
        }

        door.transform.position = endPos;
        if (doorRenderer != null)
            doorRenderer.material.color = endColor;

        door.SetActive(false);
        GameActionLock.Instance.Unlock();
    }


    private IEnumerator LowerDoor()
    {
        GameActionLock.Instance.Lock();
        Vector3 startPos = door.transform.position;
        Vector3 endPos = doorOriginalPosition;
        float elapsed = 0f;

        while (elapsed < 1f)
        {
            door.transform.position = Vector3.Lerp(startPos, endPos, elapsed);
            elapsed += Time.deltaTime * doorMoveSpeed;
            yield return null;
        }

        door.transform.position = endPos;
        GameActionLock.Instance.Unlock();
    }

    private IEnumerator FadeDoorToAlpha(float targetAlpha)
    {
        if (doorRenderer == null) yield break;

        Color startColor = doorRenderer.material.color;
        Color endColor = new Color(startColor.r, startColor.g, startColor.b, targetAlpha);
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            doorRenderer.material.color = Color.Lerp(startColor, endColor, elapsed / fadeDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        doorRenderer.material.color = endColor;
    }

    private void SetDoorAlpha(float alpha)
    {
        if (doorRenderer != null)
        {
            Color c = doorRenderer.material.color;
            c.a = alpha;
            doorRenderer.material.color = c;
        }
    }
}
