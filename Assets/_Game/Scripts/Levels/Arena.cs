using UnityEngine;

/// <summary>One of the 3 arena templates: floor, border walls, door, start and spawn points.</summary>
public class Arena : MonoBehaviour
{
    [Tooltip("Floor inside the walls, in units.")]
    public Vector2 size = new Vector2(16f, 12f);
    public Transform playerStart;
    public Transform[] spawnPoints;
    [Tooltip("Blocks the exit until the arena is cleared.")]
    public GameObject lockedDoor;
    [Tooltip("Shown when the exit is open.")]
    public GameObject openSign;
    public ExitTrigger exit;

    public bool IsLocked { get; private set; } = true;
    public PathField Paths { get; private set; }

    /// <summary>Call after the obstacle layout is in place.</summary>
    public void BuildPaths() => Paths = new PathField(size);

    public void SetLocked(bool locked)
    {
        IsLocked = locked;
        lockedDoor.SetActive(locked);
        openSign.SetActive(!locked);
        exit.gameObject.SetActive(!locked);
    }
}
