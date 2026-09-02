using UnityEngine;

public class MainMenu : MonoBehaviour
{
    [Header("References")]
    public GameManager gameManager;

    [Header("UI")]
    public GameObject menuPanel;
    public GameObject gameplayRoot; 

    private void Start()
    {
        if (gameplayRoot != null)
            gameplayRoot.SetActive(false);

        if (menuPanel != null)
            menuPanel.SetActive(true);

        Time.timeScale = 0f; 
    }

    public void Play()
    {
        if (menuPanel != null)
            menuPanel.SetActive(false);
        if (gameplayRoot != null)
            gameplayRoot.SetActive(true);

        Time.timeScale = 1f;
        gameManager?.StartRun();
    }

    public void Quit()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}