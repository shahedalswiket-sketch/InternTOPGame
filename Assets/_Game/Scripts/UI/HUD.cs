using TMPro;
using UnityEngine;

/// <summary>In-game display: health bar, level counter and, on level 20, the boss bar.</summary>
public class HUD : MonoBehaviour
{
    public GameManager gameManager;
    public PlayerHealth playerHealth;
    public WaveSpawner waveSpawner;

    public HealthBar playerBar;
    public TextMeshProUGUI levelText;
    public HealthBar bossBar;
    [Tooltip("Shown while the exit is open.")]
    public GameObject exitHint;

    private void OnEnable()
    {
        playerHealth.OnHealthChanged += playerBar.Set;
        playerHealth.OnDamaged += playerBar.Hit;
        gameManager.OnLevelChanged += ShowLevel;
        waveSpawner.OnBossSpawned += ShowBoss;
    }

    private void OnDisable()
    {
        playerHealth.OnHealthChanged -= playerBar.Set;
        playerHealth.OnDamaged -= playerBar.Hit;
        gameManager.OnLevelChanged -= ShowLevel;
        waveSpawner.OnBossSpawned -= ShowBoss;
    }

    private void Start()
    {
        playerBar.Set(playerHealth.CurrentHP, playerHealth.MaxHP);
        ShowLevel(Mathf.Max(1, gameManager.CurrentLevel));
    }

    private void Update() => exitHint.SetActive(gameManager.State == GameState.ExitOpen);

    private void ShowLevel(int level)
    {
        levelText.text = $"LEVEL {level}/{gameManager.FinalLevel}";
        if (bossBar != null) bossBar.gameObject.SetActive(false);
    }

    private void ShowBoss(Boss boss)
    {
        if (bossBar == null) return;
        bossBar.gameObject.SetActive(true);
        bossBar.Set(boss.CurrentHP, boss.MaxHP);
        boss.OnHealthChanged += bossBar.Set;
    }
}
