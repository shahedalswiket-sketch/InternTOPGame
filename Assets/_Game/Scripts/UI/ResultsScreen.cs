using TMPro;
using UnityEngine;
using UnityEngine.UI;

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
    private void ShowWin(float time) => Show("YOU WIN!", gameManager.FinalLevel - GameManager.FirstLevel + 1, time);

    private void Show(string heading, int levelsCleared, float time)
    {
        title.text = heading;
        details.text = $"Levels cleared: {levelsCleared}/{gameManager.FinalLevel - GameManager.FirstLevel + 1}\n" +
                       $"Time survived: {(int)time / 60:00}:{(int)time % 60:00}";
        panel.SetActive(true);
        GameClock.SetPaused(true);
        UIFocus.Select(restartButton);
    }
}
