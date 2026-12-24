using UnityEngine;


[CreateAssetMenu(fileName = "WeaponUpgrade", menuName = "Upgrades/Weapon Upgrade")]
public class WeaponUpgrade : Upgrade
{
    public WeaponTrack track = WeaponTrack.FireRate;
    public float fireRateIncrease = 0.5f;
    public int bulletCountIncrease = 1;

    private void Reset()
    {
        category = UpgradeCategory.Weapon;
        displayName = "Weapon Up";
    }

    public override void Apply(Player player)
    {
        Weapon weapon = player.GetComponent<Weapon>();
        if (weapon == null) return;

        if (track == WeaponTrack.FireRate)
            weapon.fireRate += fireRateIncrease;
        else
            weapon.bulletCount += bulletCountIncrease;
    }
}