using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState { Fighting, ChoosingUpgrade, ExitOpen, Won, Lost }

// waves > door opens > upgrade > next level, boss at 20
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    // set by the LevelSelect scene, the normal menus start at 1
    public static int FirstLevel = 1;
    public static string ReturnScene = "";

    [Header("Content")]
    public LevelSet levelSet;
    [Tooltip("The scene that the Main Menu buttons go back to.")]
    public string menuScene = SceneNames.MainMenu;
    [Tooltip("Off in the Phase 1 scene: upgrades arrive in Week 2 of the GDD.")]
    public bool offerUpgrades = true;

    [Header("Scene references")]
    public LevelManager levelManager;
    public WaveSpawner waveSpawner;
    public UpgradeSystem upgradeSystem;
    public Player player;

    [Header("Timing")]
    public float delayBeforeWaves = 1f;
    public float delayBeforeUpgrade = 0.7f;
    public float delayBeforeResults = 1.5f;

    public int CurrentLevel { get; private set; }
    public int FinalLevel => LevelSet.LevelCount;
    public GameState State { get; private set; }
    public float RunTime { get; private set; }
    public PlayerHealth PlayerHealth { get; private set; }

    public event Action<int> OnLevelChanged;
    public event Action<int, float> OnGameOver;
    public event Action<float> OnGameWon;

    private void Awake()
    {
        Instance = this;
        GameClock.Reset();
        PlayerHealth = player.GetComponent<PlayerHealth>();
    }

    private void OnEnable()
    {
        waveSpawner.OnAllWavesCleared += HandleArenaCleared;
        levelManager.OnExitReached += NextLevel;
        PlayerHealth.OnDied += HandlePlayerDied;
        if (upgradeSystem != null) upgradeSystem.OnUpgradeApplied += HandleUpgradeApplied;
    }

    private void OnDisable()
    {
        waveSpawner.OnAllWavesCleared -= HandleArenaCleared;
        levelManager.OnExitReached -= NextLevel;
        PlayerHealth.OnDied -= HandlePlayerDied;
        if (upgradeSystem != null) upgradeSystem.OnUpgradeApplied -= HandleUpgradeApplied;
    }

    private void Start() => StartLevel(FirstLevel);

    private void Update()
    {
        if (State != GameState.Won && State != GameState.Lost)
            RunTime += Time.deltaTime;
    }

    public void StartLevel(int level)
    {
        StopAllCoroutines();
        CurrentLevel = Mathf.Clamp(level, 1, FinalLevel);
        State = GameState.Fighting;

        LevelData data = levelSet.GetLevel(CurrentLevel);
        // uncomment to see in the Console: level number and arena
        // Debug.Log("Level " + CurrentLevel + "  " + data.arenaSize + "  x" + data.statMultiplier);
        ProjectilePool.Instance.ReturnAll();
        levelManager.LoadLevel(data);
        player.Teleport(levelManager.Arena.playerStart.position);
        if (CameraFollow.Instance != null) CameraFollow.Instance.EnterArena(levelManager.Arena.size);

        OnLevelChanged?.Invoke(CurrentLevel);
        StartCoroutine(BeginWaves(data));
    }

    private IEnumerator BeginWaves(LevelData data)
    {
        yield return new WaitForSeconds(delayBeforeWaves);
        waveSpawner.StartWaves(data, levelManager.Arena);
    }

    private void HandleArenaCleared()
    {
        if (State != GameState.Fighting || PlayerHealth.IsDead) return;
        // uncomment to see in the Console
        // Debug.Log("Level " + CurrentLevel + " cleared");

        ProjectilePool.Instance.ReturnAll();

        if (CurrentLevel >= FinalLevel)
        {
            StartCoroutine(WinRoutine());
            return;
        }

        levelManager.UnlockDoor();
        if (AudioManager.Instance != null) AudioManager.Instance.PlayLevelClear();

        if (offerUpgrades && upgradeSystem != null)
            StartCoroutine(OfferUpgrade());
        else
            State = GameState.ExitOpen;
    }

    private IEnumerator OfferUpgrade()
    {
        State = GameState.ChoosingUpgrade;
        yield return new WaitForSeconds(delayBeforeUpgrade);
        upgradeSystem.OfferChoices();
    }

    private void HandleUpgradeApplied() => State = GameState.ExitOpen;

    private void NextLevel()
    {
        if (State == GameState.ExitOpen)
            StartLevel(CurrentLevel + 1);
    }

    private void HandlePlayerDied()
    {
        if (State == GameState.Won || State == GameState.Lost) return;
        State = GameState.Lost;
        // uncomment to see in the Console
        // Debug.Log("Game over at level " + CurrentLevel);
        waveSpawner.StopWaves();
        StartCoroutine(LoseRoutine());
    }

    private IEnumerator LoseRoutine()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayLose();
        yield return new WaitForSeconds(delayBeforeResults);
        OnGameOver?.Invoke(CurrentLevel - FirstLevel, RunTime);
    }

    private IEnumerator WinRoutine()
    {
        State = GameState.Won;
        // uncomment to see in the Console
        // Debug.Log("You win! time: " + RunTime);
        PlayerHealth.SetInvulnerable(true);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayWin();
        yield return new WaitForSeconds(delayBeforeResults);
        OnGameWon?.Invoke(RunTime);
    }

    public void Restart()
    {
        GameClock.Reset();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        GameClock.Reset();
        SceneManager.LoadScene(ReturnScene != "" ? ReturnScene : menuScene);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void ClearSelection()
    {
        FirstLevel = 1;
        ReturnScene = "";
    }
}
