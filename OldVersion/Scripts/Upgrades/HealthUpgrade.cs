using UnityEngine;

[CreateAssetMenu(fileName = "HealthUpgrade", menuName = "Upgrades/Health Upgrade")]
public class HealthUpgrade : Upgrade
{
    public float amount = 2f;

    private void Reset()
    {
        category = UpgradeCategory.Health;
        displayName = "Health Up";
    }

    public override void Apply(Player player)
    {
        PlayerHealth health = player.GetComponent<PlayerHealth>();
        if (health != null)
            health.ApplyHealthUpgrade(amount);
    }
}