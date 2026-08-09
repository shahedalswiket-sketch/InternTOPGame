using UnityEngine;

public class Gamemanager : MonoBehaviour
{
    public static Gamemanager Instance { get; private set; }

    [Header("State")]
    public int currentLevel = 1;
    public int finalLevel = 20;

    [Header("References")]
    public LevelManager levelManager;
    public Wavespawner waveSpawner;
    public PlayerHealth playerHealth;

    // UIManager subscribes to this to update the "Level X/20" text
    public System.Action<int> OnLevelChanged;

    private void Awake()
    {
        Instance = this;
    }

    private void OnEnable()
    {
        if (waveSpawner != null)
            waveSpawner.OnAllWavesCleared += HandleArenaCleared;
        if (playerHealth != null)
            playerHealth.OnDied += GameOver;
    }

    private void OnDisable()
    {
        if (waveSpawner != null)
            waveSpawner.OnAllWavesCleared -= HandleArenaCleared;
        if (playerHealth != null)
            playerHealth.OnDied -= GameOver;
    }

    private void Start()
    {
        StartRun();
    }

    public void StartRun()
    {
        currentLevel = 1;
        Time.timeScale = 1f;
        OnLevelChanged?.Invoke(currentLevel);
        levelManager?.LoadArena();
        waveSpawner?.StartWaves();
    }

    private void HandleArenaCleared()
    {
        levelManager?.UnlockDoor();
   
        NextLevel();
    }

    public void NextLevel()
    {
        currentLevel++;

        if (currentLevel > finalLevel)
        {
       
            Debug.Log("Reached the end of the greybox loop - boss arena not built yet.");
            return;
        }

        OnLevelChanged?.Invoke(currentLevel);
        levelManager?.LoadArena();
        waveSpawner?.StartWaves();
    }

    public void GameOver()
    {
        Debug.Log("Game Over - reached level " + currentLevel);
        Time.timeScale = 0f; 
    }
}
