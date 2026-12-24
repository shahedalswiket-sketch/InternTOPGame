using UnityEngine;

[CreateAssetMenu(fileName = "SpeedUpgrade", menuName = "Upgrades/Speed Upgrade")]
public class SpeedUpgrade : Upgrade
{
    public float amount = 0.5f;

    private void Reset()
    {
        category = UpgradeCategory.Speed;
        displayName = "Speed Up";
    }

    public override void Apply(Player player)
    {
        player.moveSpeed += amount;
    }
}