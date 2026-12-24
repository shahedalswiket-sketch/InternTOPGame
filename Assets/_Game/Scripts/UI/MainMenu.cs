using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Play opens the 20 levels. Phase 1 opens the Week 1 milestone scene.</summary>
public class MainMenu : MonoBehaviour
{
    public Button playButton;
    public Button phase1Button;
    public Button quitButton;

    [Header("Scenes to open (names, must be in Build Settings)")]
    public string levelsScene = SceneNames.Levels;
    public string phase1Scene = SceneNames.Phase1;

    private void Start()
    {
        GameClock.Reset();
        playButton.onClick.AddListener(() => SceneManager.LoadScene(levelsScene));
        phase1Button.onClick.AddListener(() => SceneManager.LoadScene(phase1Scene));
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
