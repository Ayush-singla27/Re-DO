using UnityEngine;

public class GameActionLock : MonoBehaviour
{
    public static GameActionLock Instance { get; private set; }

    public int lockCount = 0;

    public bool IsLocked => lockCount > 0;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void Lock()
    {
        lockCount++;
    }

    public void Unlock()
    {
        lockCount = Mathf.Max(0, lockCount - 1);
    }
}
