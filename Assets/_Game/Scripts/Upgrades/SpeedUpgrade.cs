using UnityEngine;

[CreateAssetMenu(fileName = "SpeedUpgrade", menuName = "Game/Upgrades/Speed")]
public class SpeedUpgrade : Upgrade
{
    public float extraMoveSpeed = 0.4f;

    public override UpgradeCategory Category => UpgradeCategory.Speed;
    public override void Apply(Player player) => player.AddMoveSpeed(extraMoveSpeed);
}
