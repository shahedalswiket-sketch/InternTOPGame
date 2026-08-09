using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("References")]
    public PlayerHealth playerHealth;
    public Gamemanager gameManager;

    [Header("UI Elements")]
    public Slider healthSlider;
    public TextMeshProUGUI levelText;

    private void OnEnable()
    {
        if (playerHealth != null)
            playerHealth.OnHealthChanged += UpdateHealthBar;
        if (gameManager != null)
            gameManager.OnLevelChanged += UpdateLevelCounter;
    }

    private void OnDisable()
    {
        if (playerHealth != null)
            playerHealth.OnHealthChanged -= UpdateHealthBar;
        if (gameManager != null)
            gameManager.OnLevelChanged -= UpdateLevelCounter;
    }

    private void Start()
    {
        if (playerHealth != null)
            UpdateHealthBar(playerHealth.currentHP, playerHealth.maxHP);
        if (gameManager != null)
            UpdateLevelCounter(gameManager.currentLevel);
    }

    public void UpdateHealthBar(float current, float max)
    {
        if (healthSlider == null) return;
        healthSlider.maxValue = max;
        healthSlider.value = current;
    }

    public void UpdateLevelCounter(int level)
    {
        if (levelText == null || gameManager == null) return;
        levelText.text = $"Level {level}/{gameManager.finalLevel}";
    }
}
