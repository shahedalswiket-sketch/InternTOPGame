using System;
using System.Collections.Generic;
using UnityEngine;

// one health, one speed, one weapon card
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
        // uncomment to see in the Console: which card was picked
        // Debug.Log("Upgrade: " + upgrade.displayName);
        Feedback.UpgradePicked(player.transform.position);
        OnUpgradeApplied?.Invoke();
    }
}
