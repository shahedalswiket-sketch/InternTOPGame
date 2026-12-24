using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// After each cleared arena offers exactly 3 choices: one Health, one Speed, one Weapon.
/// The weapon card is one of its two tracks at random, and tracks can mix during a run.
/// </summary>
public class UpgradeSystem : MonoBehaviour
{
    public Player player;
    public List<Upgrade> allUpgrades = new List<Upgrade>();

    public event Action<List<Upgrade>> OnChoicesReady;
    public event Action OnUpgradeApplied;

    public void OfferChoices()
    {
        List<Upgrade> choices = new List<Upgrade>();
        foreach (UpgradeCategory category in Enum.GetValues(typeof(UpgradeCategory)))
        {
            List<Upgrade> options = allUpgrades.FindAll(u => u.Category == category && u.IsAvailable(player));
            if (options.Count > 0) choices.Add(options[UnityEngine.Random.Range(0, options.Count)]);
        }
        OnChoicesReady?.Invoke(choices);
    }

    public void Choose(Upgrade upgrade)
    {
        upgrade.Apply(player);
        Feedback.UpgradePicked(player.transform.position);
        OnUpgradeApplied?.Invoke();
    }
}
