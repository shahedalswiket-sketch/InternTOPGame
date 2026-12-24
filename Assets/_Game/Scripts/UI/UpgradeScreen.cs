using System.Collections.Generic;
using UnityEngine;

/// <summary>Shows the 3 upgrade cards and pauses the game until one is picked.</summary>
public class UpgradeScreen : MonoBehaviour
{
    public UpgradeSystem upgradeSystem;
    public GameObject panel;
    [Tooltip("Exactly 3 cards: Health, Speed, Weapon.")]
    public UpgradeCard[] cards;

    private void OnEnable() => upgradeSystem.OnChoicesReady += Show;
    private void OnDisable() => upgradeSystem.OnChoicesReady -= Show;
    private void Start() => panel.SetActive(false);

    private void Show(List<Upgrade> choices)
    {
        panel.SetActive(true);
        GameClock.SetPaused(true);
        for (int i = 0; i < cards.Length; i++)
        {
            cards[i].gameObject.SetActive(i < choices.Count);
            if (i < choices.Count) cards[i].Show(choices[i], Pick);
        }
        UIFocus.Select(cards[0].button);
    }

    private void Pick(Upgrade upgrade)
    {
        panel.SetActive(false);
        GameClock.SetPaused(false);
        upgradeSystem.Choose(upgrade);
    }
}
