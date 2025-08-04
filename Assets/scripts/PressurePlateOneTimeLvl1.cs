using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PressurePlateOneTimeLvl1 : MonoBehaviour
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


    private IEnumerator RaiseDoorThenFadeOut()
    {
        GameActionLock.Instance.Lock();
        Vector3 startPos = door.transform.position;
        Vector3 endPos = doorOriginalPosition + Vector3.up * doorRiseHeight;

        float elapsed = 0f;

        Color startColor = doorRenderer.material.color;
        Color endColor = new Color(startColor.r, startColor.g, startColor.b, 0.4f);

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
        NotificationManager.Instance.ShowNotification("LEVEL 1");
        GameManager.Instance.currentLevel = 1;
        GameManager.Instance.maxSteps -= 30;
        GameManager.Instance.SpawnPlayer(3, new List<MovementEntry>());
        isPressed = false;
    }


}
