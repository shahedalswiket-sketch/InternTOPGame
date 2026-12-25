using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[Serializable]
public class GameVersion
{
    public string title;
    public string scene;
    public Button button;
    public GameObject characters;
    public Color background;
}

// pick a version, then any level from 1 to 20
public class LevelSelect : MonoBehaviour
{
    public GameVersion[] versions;
    public Button[] levelButtons;
    public TextMeshProUGUI heading;

    private static int chosen;

    private void Start()
    {
        GameClock.Reset();
        for (int i = 0; i < versions.Length; i++)
        {
            int index = i;
            versions[i].button.onClick.AddListener(() => Choose(index));
        }
        for (int i = 0; i < levelButtons.Length; i++)
        {
            int level = i + 1;
            levelButtons[i].onClick.AddListener(() => Play(level));
        }

        Choose(chosen);
        UIFocus.Select(versions[chosen].button);
    }

    private void Choose(int index)
    {
        chosen = index;
        for (int i = 0; i < versions.Length; i++)
        {
            versions[i].characters.SetActive(i == index);
            versions[i].button.targetGraphic.color = i == index ? Color.white : new Color(0.45f, 0.45f, 0.45f);
        }
        heading.text = versions[index].title;
        Camera.main.backgroundColor = versions[index].background;
    }

    private void Play(int level)
    {
        // uncomment to see in the Console: what was picked
        // Debug.Log(versions[chosen].title + " level " + level);
        GameManager.FirstLevel = level;
        GameManager.ReturnScene = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(versions[chosen].scene);
    }
}
