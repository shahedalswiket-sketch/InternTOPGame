using UnityEngine;

public enum WeaponTrack { FireRate, BulletCount }

[CreateAssetMenu(fileName = "WeaponUpgrade", menuName = "Game/Upgrades/Weapon")]
public class WeaponUpgrade : Upgrade
{
    public WeaponTrack track;
    [Tooltip("Extra shots per second (Fire Rate track).")]
    public float extraFireRate = 0.6f;
    [Tooltip("Extra bullets per shot (Bullet Count track).")]
    public int extraBullets = 1;

    public override UpgradeCategory Category => UpgradeCategory.Weapon;

    public override bool IsAvailable(Player player) =>
        track == WeaponTrack.FireRate || player.Weapon.BulletCount < Weapon.MaxBullets;

    public override void Apply(Player player)
    {
        if (track == WeaponTrack.FireRate) player.Weapon.AddFireRate(extraFireRate);
        else player.Weapon.AddBullets(extraBullets);
    }
}
