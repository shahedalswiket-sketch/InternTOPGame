using UnityEngine;

public enum UpgradeCategory { Health, Speed, Weapon }

/// <summary>One card on the upgrade screen.</summary>
public abstract class Upgrade : ScriptableObject
{
    public string displayName = "Upgrade";
    [TextArea] public string description = "";
    public Sprite icon;

    public abstract UpgradeCategory Category { get; }
    public virtual bool IsAvailable(Player player) => true;
    public abstract void Apply(Player player);
}
