using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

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
        GameManager.ClearSelection();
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
