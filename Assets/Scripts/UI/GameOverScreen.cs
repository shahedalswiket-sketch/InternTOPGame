using UnityEngine;
using TMPro;

public class GameOverScreen : MonoBehaviour
{
    [Header("References")]
    public GameManager gameManager;

    [Header("UI")]
    public GameObject panel;
    public TextMeshProUGUI titleText;   
    public TextMeshProUGUI resultsText;

    private void OnEnable()
    {
        if (gameManager != null)
        {
            gameManager.OnGameOver += ShowGameOver;
            gameManager.OnGameWon += ShowWin;
        }
    }

    private void OnDisable()
    {
        if (gameManager != null)
        {
            gameManager.OnGameOver -= ShowGameOver;
            gameManager.OnGameWon -= ShowWin;
        }
    }

    private void Start()
    {
        if (panel != null)
            panel.SetActive(false);
    }

    private void ShowGameOver(int levelReached, float timeSurvived)
    {
        if (titleText != null) titleText.text = "Game Over";
        if (resultsText != null) resultsText.text = BuildResultsString(levelReached, timeSurvived);
        if (panel != null) panel.SetActive(true);
    }

    private void ShowWin(float timeSurvived)
    {
        if (titleText != null) titleText.text = "You Win!";
        if (resultsText != null) resultsText.text = BuildResultsString(20, timeSurvived);
        if (panel != null) panel.SetActive(true);
    }

    private string BuildResultsString(int levelReached, float timeSurvived)
    {
        int minutes = Mathf.FloorToInt(timeSurvived / 60f);
        int seconds = Mathf.FloorToInt(timeSurvived % 60f);
        return $"Reached Level {levelReached}/20\nSurvived {minutes}m {seconds}s";
    }

    
    public void Restart()
    {
        gameManager?.RestartRun();
    }
}