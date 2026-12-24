using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Play opens the 20 levels. Phase 1 opens the Week 1 milestone scene.</summary>
public class MainMenu : MonoBehaviour
{
    public Button playButton;
    public Button phase1Button;
    public Button quitButton;

    private void Start()
    {
        GameClock.Reset();
        playButton.onClick.AddListener(() => SceneManager.LoadScene(SceneNames.Levels));
        phase1Button.onClick.AddListener(() => SceneManager.LoadScene(SceneNames.Phase1));
        quitButton.onClick.AddListener(Quit);
        UIFocus.Select(playButton);
    }

    private static void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
