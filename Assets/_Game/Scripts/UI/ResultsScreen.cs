using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Win or lose screen: levels cleared and time survived.</summary>
public class ResultsScreen : MonoBehaviour
{
    public GameManager gameManager;
    public GameObject panel;
    public TextMeshProUGUI title;
    public TextMeshProUGUI details;
    public Button restartButton;
    public Button menuButton;

    private void OnEnable()
    {
        gameManager.OnGameOver += ShowLose;
        gameManager.OnGameWon += ShowWin;
    }

    private void OnDisable()
    {
        gameManager.OnGameOver -= ShowLose;
        gameManager.OnGameWon -= ShowWin;
    }

    private void Start()
    {
        panel.SetActive(false);
        restartButton.onClick.AddListener(gameManager.Restart);
        menuButton.onClick.AddListener(gameManager.GoToMainMenu);
    }

    private void ShowLose(int levelsCleared, float time) => Show("GAME OVER", levelsCleared, time);
    private void ShowWin(float time) => Show("YOU WIN!", gameManager.FinalLevel, time);

    private void Show(string heading, int levelsCleared, float time)
    {
        title.text = heading;
        details.text = $"Levels cleared: {levelsCleared}/{gameManager.FinalLevel}\n" +
                       $"Time survived: {(int)time / 60:00}:{(int)time % 60:00}";
        panel.SetActive(true);
        GameClock.SetPaused(true);
        UIFocus.Select(restartButton);
    }
}
