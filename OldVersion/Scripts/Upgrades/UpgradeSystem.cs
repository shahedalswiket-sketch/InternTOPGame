using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class UpgradeSystem : MonoBehaviour
{
    [Header("Drag every Upgrade asset here (Health/Speed/Weapon variants)")]
    public List<Upgrade> allUpgrades = new List<Upgrade>();

    [Header("References")]
    public Player player;

    [Header("VFX (optional - Week 3)")]
    public GameObject pickupVfxPrefab;

 
    public System.Action<List<Upgrade>> OnChoicesReady;

    public System.Action OnUpgradeApplied;

    public void OfferChoices()
    {
        List<Upgrade> choices = new List<Upgrade>();

        foreach (UpgradeCategory category in System.Enum.GetValues(typeof(UpgradeCategory)))
        {
            List<Upgrade> options = allUpgrades.Where(u => u.category == category).ToList();
            if (options.Count == 0) continue;

            Upgrade pick = options[Random.Range(0, options.Count)];
            choices.Add(pick);
        }

        OnChoicesReady?.Invoke(choices);
    }

    public void ApplyUpgrade(Upgrade upgrade)
    {
        if (player != null && upgrade != null)
        {
            upgrade.Apply(player);
            if (pickupVfxPrefab != null)
                Instantiate(pickupVfxPrefab, player.transform.position, Quaternion.identity);
        }

        OnUpgradeApplied?.Invoke();
    }
}