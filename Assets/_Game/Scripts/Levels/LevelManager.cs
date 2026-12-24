using System;
using UnityEngine;

/// <summary>Builds a level: one arena template plus that level's obstacle layout. Owns the door.</summary>
public class LevelManager : MonoBehaviour
{
    [Header("The 3 arena templates")]
    public Arena smallArena;
    public Arena mediumArena;
    public Arena largeArena;

    public Arena Arena { get; private set; }
    public event Action OnExitReached;

    public void LoadLevel(LevelData data)
    {
        if (Arena != null)
        {
            Arena.gameObject.SetActive(false);
            Destroy(Arena.gameObject);
        }

        Arena = Instantiate(TemplateFor(data.arenaSize), transform);
        if (data.obstacleLayout != null) Instantiate(data.obstacleLayout, Arena.transform);
        Arena.SetLocked(true);
        Arena.exit.OnPlayerEntered += () => OnExitReached?.Invoke();
        Physics.SyncTransforms();
        Arena.BuildPaths();
    }

    public void UnlockDoor() => Arena.SetLocked(false);

    private Arena TemplateFor(ArenaSize size)
    {
        switch (size)
        {
            case ArenaSize.Medium: return mediumArena;
            case ArenaSize.Large: return largeArena;
            default: return smallArena;
        }
    }
}
