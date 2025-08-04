using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class TrapPressurePlate : MonoBehaviour
{
    public float pressDepth = 0.15f;
    public List<GameObject> arrowHolders;
    public GameObject arrowPrefab;
    public float arrowSpeed = 10f;
    public float maxArrowLifeTime = 5f;
    public LayerMask wallLayer;

    private Vector3 originalPosition;
    private bool isPressed = false;
    private List<GameObject> activeArrows = new List<GameObject>();
    public int trapTriggerAfterXTruns = 3;
    public int lastTriggeredTurn = -5;
    public AudioClip arrowSpawnSound;


    private void Start()
    {
        originalPosition = transform.position;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isPressed) return;
        int currentTurn = GameManager.Instance.turnCount;
        if (currentTurn - lastTriggeredTurn < trapTriggerAfterXTruns)
        {
            return;
        }
        lastTriggeredTurn = currentTurn;
        transform.position = originalPosition - new Vector3(0, pressDepth, 0);
        isPressed = true;

        GameObject audioObject = new GameObject("ArrowSpawnSound");
        audioObject.transform.position = this.transform.position;
        AudioSource src = audioObject.AddComponent<AudioSource>();
        src.clip = arrowSpawnSound;
        src.volume = 0.8f;
        src.pitch = Random.Range(0.95f, 1.05f);
        src.Play();
        foreach (GameObject holder in arrowHolders)
        {
            if (holder != null && arrowPrefab != null)
            {
                GameObject arrow = Instantiate(arrowPrefab, holder.transform.position, holder.transform.rotation);
                activeArrows.Add(arrow);
            }
        }
        Destroy(audioObject, arrowSpawnSound.length);
    }

    private void OnTriggerExit(Collider other)
    {
        transform.position = originalPosition;
        isPressed = false;

        foreach (GameObject arrow in activeArrows)
        {
            if (arrow != null)
                StartCoroutine(FireArrow(arrow));
        }

        activeArrows.Clear();
    }

    private IEnumerator FireArrow(GameObject arrow)
    {
        GameActionLock.Instance.Lock();

        float elapsed = 0f;
        Vector3 direction = arrow.transform.right ;

        while (elapsed < maxArrowLifeTime)
        {
            float step = arrowSpeed * Time.deltaTime;
            Vector3 nextPos = arrow.transform.position + direction * step;

            if (Physics.Raycast(arrow.transform.position, direction, out RaycastHit hit, step, wallLayer))
            {
                arrow.transform.position = hit.point;
                Destroy(arrow);
                break;
            }
            if (Physics.Raycast(arrow.transform.position, direction, out RaycastHit hit1, step))
            {
                if (hit1.collider.CompareTag("Player"))
                {
                    GameManager.Instance.DeductLifeAndRespawnPlayer();
                }
            }

            arrow.transform.position = nextPos;
            elapsed += Time.deltaTime;
            yield return null;
        }

        if (arrow != null)
        {
            Destroy(arrow);
        }

        GameActionLock.Instance.Unlock();
    }
}
