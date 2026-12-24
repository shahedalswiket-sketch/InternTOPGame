using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>Start (gamepad) or Escape opens and closes it.</summary>
public class PauseMenu : MonoBehaviour
{
    public GameManager gameManager;
    public GameObject panel;
    public Button resumeButton;
    public Button restartButton;
    public Button menuButton;

    private void Start()
    {
        panel.SetActive(false);
        resumeButton.onClick.AddListener(() => SetOpen(false));
        restartButton.onClick.AddListener(gameManager.Restart);
        menuButton.onClick.AddListener(gameManager.GoToMainMenu);
    }

    private void Update()
    {
        bool pressed =
            (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) ||
            (Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame);
        if (!pressed) return;

        // Another screen (upgrades) already paused the game, or the run is over.
        if (!panel.activeSelf && GameClock.IsPaused) return;
        if (gameManager.State == GameState.Won || gameManager.State == GameState.Lost) return;
        SetOpen(!panel.activeSelf);
    }

    private void SetOpen(bool open)
    {
        panel.SetActive(open);
        GameClock.SetPaused(open);
        if (open) UIFocus.Select(resumeButton);
    }
}
