using UnityEngine;

[CreateAssetMenu(fileName = "HealthUpgrade", menuName = "Game/Upgrades/Health")]
public class HealthUpgrade : Upgrade
{
    public float extraMaxHP = 2f;

    public override UpgradeCategory Category => UpgradeCategory.Health;
    public override void Apply(Player player) => player.Health.ApplyHealthUpgrade(extraMaxHP);
}
