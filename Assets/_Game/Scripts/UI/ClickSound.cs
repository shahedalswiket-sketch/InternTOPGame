using UnityEngine;
using UnityEngine.UI;

/// <summary>Add to any button to give it the UI click sound.</summary>
[RequireComponent(typeof(Button))]
public class ClickSound : MonoBehaviour
{
    private void Awake() => GetComponent<Button>().onClick.AddListener(() =>
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
    });
}
