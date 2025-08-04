using UnityEngine;

[System.Serializable]
public class MovementEntry
{
    public Vector3 direction;

    public MovementEntry(Vector3 dir)
    {
        direction = dir;
    }
}
