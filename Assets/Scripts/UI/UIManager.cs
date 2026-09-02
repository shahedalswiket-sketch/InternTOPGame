using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("References")]
    public PlayerHealth playerHealth;
    public GameManager gameManager;
    public UpgradeSystem upgradeSystem;

    [Header("HUD Elements")]
    public Slider healthSlider;
    public TextMeshProUGUI levelText;

    [Header("Upgrade Choice UI - assign exactly 3 buttons, each with a TMP text child")]
    public GameObject upgradePanel;
    public Button[] upgradeButtons;        
    public TextMeshProUGUI[] upgradeLabels; 

    private void OnEnable()
    {
        if (playerHealth != null)
            playerHealth.OnHealthChanged += UpdateHealthBar;
        if (gameManager != null)
            gameManager.OnLevelChanged += UpdateLevelCounter;
        if (upgradeSystem != null)
            upgradeSystem.OnChoicesReady += ShowUpgradeChoice;
    }

    private void OnDisable()
    {
        if (playerHealth != null)
            playerHealth.OnHealthChanged -= UpdateHealthBar;
        if (gameManager != null)
            gameManager.OnLevelChanged -= UpdateLevelCounter;
        if (upgradeSystem != null)
            upgradeSystem.OnChoicesReady -= ShowUpgradeChoice;
    }

    private void Start()
    {
        if (playerHealth != null)
            UpdateHealthBar(playerHealth.currentHP, playerHealth.maxHP);
        if (gameManager != null)
            UpdateLevelCounter(gameManager.currentLevel);
        if (upgradePanel != null)
            upgradePanel.SetActive(false);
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

    public void ShowUpgradeChoice(List<Upgrade> choices)
    {
        if (upgradePanel == null) return;

        upgradePanel.SetActive(true);
        Time.timeScale = 0f; 

        for (int i = 0; i < upgradeButtons.Length; i++)
        {
            if (i >= choices.Count)
            {
                upgradeButtons[i].gameObject.SetActive(false);
                continue;
            }

            upgradeButtons[i].gameObject.SetActive(true);
            Upgrade upgrade = choices[i];

            if (upgradeLabels.Length > i && upgradeLabels[i] != null)
                upgradeLabels[i].text = $"{upgrade.displayName}\n{upgrade.description}";

            upgradeButtons[i].onClick.RemoveAllListeners();
            upgradeButtons[i].onClick.AddListener(() => OnUpgradeButtonClicked(upgrade));
        }
    }

    private void OnUpgradeButtonClicked(Upgrade chosen)
    {
        upgradePanel.SetActive(false);
        Time.timeScale = 1f;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayUIClick();

        upgradeSystem.ApplyUpgrade(chosen);
    }
}