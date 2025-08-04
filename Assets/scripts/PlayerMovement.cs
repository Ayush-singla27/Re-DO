using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{

    public float moveDistance = 1.1f;
    public float rayLength = 1.2f;
    public LayerMask wallLayer;
    public float slideSpeed = 3f;

    public int StepCount = 0;

    private bool isMoving = false;
    public List<MovementEntry> movementHistory = new List<MovementEntry>();
    private float lastInputTime = 0f;
    public bool isGhost;
    public List<MovementEntry> ghostMovement;
    public int ghostMovementItr;
    public LayerMask tileLayer;


    void Start()
    {
        lastInputTime = Time.time;
    }

    public void Initialize(List<MovementEntry> ghostMoves)
    {
        if (ghostMoves.Count != 0)
        {
            ghostMovement = ghostMoves;
            isGhost = true;
            ghostMovementItr = 0;
            // StartCoroutine(ReplayMovements());
        }
    }
    // public IEnumerator ReplayMovements()
    // {
    //     foreach (var move in ghostMovement)
    //     {
    //         yield return new WaitForSeconds(move.timestamp);

    //         Vector3 targetPosition = transform.position + move.direction * moveDistance;
    //         // yield return StartCoroutine(SmoothMove(transform.position, targetPosition));
    //         yield return StartCoroutine(MoveToPosition(targetPosition, move.direction));
    //     }
    // }

    private void Update()
    {
        PlayerMovementLogic();
    }

    void PlayerMovementLogic()
    {
        if (isMoving || GameActionLock.Instance.IsLocked) return;

        Vector3 direction = GetInputDirection();
        if (direction != Vector3.zero && isGhost)
        {
            if (ghostMovementItr < ghostMovement.Count)
            {
                direction = ghostMovement[ghostMovementItr].direction;
                ghostMovementItr++;
            }
            else
            {
                direction = Vector3.zero;
            }
        }
        if (direction != Vector3.zero && CanMoveInDirection(direction))
        {
            float timeSinceLastInput = Time.time - lastInputTime;
            lastInputTime = Time.time;

            movementHistory.Add(new MovementEntry(direction));

            Vector3 targetPosition = transform.position + direction * moveDistance;
            StartCoroutine(MoveToPosition(targetPosition, direction));
        }

        DrawDebugRays();
    }

    private Vector3 GetInputDirection()
    {
        if (Input.GetKeyDown(KeyCode.W)) return Vector3.forward;
        if (Input.GetKeyDown(KeyCode.S)) return Vector3.back;
        if (Input.GetKeyDown(KeyCode.A)) return Vector3.left;
        if (Input.GetKeyDown(KeyCode.D)) return Vector3.right;
        return Vector3.zero;
    }

    private bool CanMoveInDirection(Vector3 direction)
    {
        Vector3 origin = transform.position;
        bool isBlocked = Physics.Raycast(origin, direction, rayLength, wallLayer);
        return !isBlocked;
    }

    private bool IsStandingOnIce()
    {
        Vector3 origin = transform.position + Vector3.up * 0.1f;
        if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, 1.2f))
        {
            return hit.collider.CompareTag("Ice");
        }
        return false;
    }

    private IEnumerator MoveToPosition(Vector3 target, Vector3 direction)
    {
        isMoving = true;

        yield return StartCoroutine(SmoothMove(transform.position, target));
        StepCount++;
        GameManager.Instance.UpdateStepText(StepCount);
        if (!isGhost) GameManager.Instance.turnCount++;

        while (IsStandingOnIce() && CanMoveInDirection(direction))
        {
            Vector3 nextTarget = transform.position + direction * moveDistance;
            yield return StartCoroutine(SmoothMove(transform.position, nextTarget));
        }
        SnapToTileBelow();
        isMoving = false;
    }

    private IEnumerator SmoothMove(Vector3 start, Vector3 end)
    {
        float elapsed = 0f;
        float duration = moveDistance / slideSpeed;

        while (elapsed < duration)
        {
            transform.position = Vector3.Lerp(start, end, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.position = end;
    }

    private void DrawDebugRays()
    {
        Vector3 origin = transform.position;
        Debug.DrawRay(origin, Vector3.forward * rayLength, Color.green);
        Debug.DrawRay(origin, Vector3.back * rayLength, Color.red);
        Debug.DrawRay(origin, Vector3.left * rayLength, Color.blue);
        Debug.DrawRay(origin, Vector3.right * rayLength, Color.yellow);
        Debug.DrawRay(origin, Vector3.down , Color.cyan); // Downward ray
    }
    private void SnapToTileBelow()
    {
        Vector3 origin = transform.position + Vector3.up * 0.5f;
        if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, 2f ,tileLayer))
        {
            print(hit.transform.name);
            Vector3 center = hit.collider.bounds.center;
            transform.position = new Vector3(center.x, transform.position.y, center.z);
        }
        else
        {
            Debug.LogWarning("No tile found below player to snap to.");
        }
    }

}
