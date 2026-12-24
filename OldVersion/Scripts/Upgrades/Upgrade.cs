using UnityEngine;

public abstract class Upgrade : ScriptableObject
{
    public UpgradeCategory category;
    public string displayName = "Upgrade";
    [TextArea] public string description = "";

    public abstract void Apply(Player player);
}