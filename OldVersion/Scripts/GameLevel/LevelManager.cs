using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [Header("State")]
    public ArenaSize arenaSize = ArenaSize.Small;
    public bool doorLocked = true;

    [Header("Door (greybox: just enable/disable a blocking object)")]
    public GameObject door;

    public void LoadArena()
    {
        doorLocked = true;
        if (door != null)
            door.SetActive(true);

    
    }

    public void UnlockDoor()
    {
        doorLocked = false;
        if (door != null)
            door.SetActive(false); 
    }
}
