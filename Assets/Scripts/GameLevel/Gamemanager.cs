using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("State")]
    public int currentLevel = 1;
    public int finalLevel = 20;

    [Header("References")]
    public LevelManager levelManager;
    public WaveSpawner waveSpawner;
    public PlayerHealth playerHealth;
    public UpgradeSystem upgradeSystem;

    [Header("Boss (activated once currentLevel exceeds finalLevel)")]
    public GameObject bossArena; 
    public GameObject regularArena; 

    public System.Action<int> OnLevelChanged;
    public System.Action<int, float> OnGameOver; 
    public System.Action<float> OnGameWon;       

    private float runStartTime;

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
        if (upgradeSystem != null)
            upgradeSystem.OnUpgradeApplied += NextLevel;
    }

    private void OnDisable()
    {
        if (waveSpawner != null)
            waveSpawner.OnAllWavesCleared -= HandleArenaCleared;
        if (playerHealth != null)
            playerHealth.OnDied -= GameOver;
        if (upgradeSystem != null)
            upgradeSystem.OnUpgradeApplied -= NextLevel;
    }

    private void Start()
    {
     
    }

    public void StartRun()
    {
        currentLevel = 1;
        Time.timeScale = 1f;
        runStartTime = Time.time;

        if (bossArena != null) bossArena.SetActive(false);
        if (regularArena != null) regularArena.SetActive(true);

        OnLevelChanged?.Invoke(currentLevel);
        levelManager?.LoadArena();
        waveSpawner?.StartWaves();
    }

    private void HandleArenaCleared()
    {
        levelManager?.UnlockDoor();

        if (upgradeSystem != null)
            upgradeSystem.OfferChoices(); 
        else
            NextLevel(); 
    }

    public void NextLevel()
    {
        currentLevel++;

        if (currentLevel > finalLevel)
        {
            StartBossFight();
            return;
        }

        OnLevelChanged?.Invoke(currentLevel);
        levelManager?.LoadArena();
        waveSpawner?.StartWaves();
    }

    private void StartBossFight()
    {
        Debug.Log("Level 20 cleared - starting the boss fight.");

        if (regularArena != null) regularArena.SetActive(false);
        if (bossArena != null) bossArena.SetActive(true);

      
    }

    
    public void WinGame()
    {
        float timeSurvived = Time.time - runStartTime;
        Debug.Log("You Win! Time: " + timeSurvived.ToString("F1") + "s");
        Time.timeScale = 0f;
        OnGameWon?.Invoke(timeSurvived);
    }

    public void GameOver()
    {
        float timeSurvived = Time.time - runStartTime;
        Debug.Log("Game Over - reached level " + currentLevel + " - Time: " + timeSurvived.ToString("F1") + "s");
        Time.timeScale = 0f; 
        OnGameOver?.Invoke(currentLevel, timeSurvived);
    }

    
    public void RestartRun()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }
}