using UnityEngine;

/// <summary>The pistol. Upgrades raise its fire rate or its bullet count.</summary>
public class Weapon : MonoBehaviour
{
    public const int MaxBullets = 7;

    public Projectile projectilePrefab;
    [Tooltip("Where bullets appear. Keep it at height 1, the middle of the standard collider.")]
    public Transform muzzle;
    public GameObject muzzleFlashPrefab;
    public CharacterVisual visual;

    public float FireRate { get; private set; }
    public int BulletCount { get; private set; }

    private PlayerStats stats;
    private float nextShotTime;

    public void Setup(PlayerStats playerStats)
    {
        stats = playerStats;
        FireRate = stats.fireRate;
        BulletCount = stats.bulletCount;
    }

    public void AddFireRate(float amount) => FireRate += amount;
    public void AddBullets(int amount) => BulletCount = Mathf.Min(MaxBullets, BulletCount + amount);

    public bool TryFire(Vector3 direction)
    {
        if (Time.time < nextShotTime) return false;
        nextShotTime = Time.time + 1f / FireRate;

        float firstAngle = -stats.spreadAngle * (BulletCount - 1) * 0.5f;
        for (int i = 0; i < BulletCount; i++)
        {
            Vector3 shot = Quaternion.Euler(0f, firstAngle + stats.spreadAngle * i, 0f) * direction;
            ProjectilePool.Instance.Fire(projectilePrefab, MuzzlePosition(), shot, stats.bulletSpeed, stats.damage);
        }

        visual.PlayAttack();
        Feedback.Shoot(muzzleFlashPrefab, muzzle.position, direction);
        return true;
    }

    // Standing against a wall must not let the muzzle poke through to the other side.
    private Vector3 MuzzlePosition()
    {
        Vector3 chest = transform.position + Vector3.up * muzzle.position.y;
        return Physics.Linecast(chest, muzzle.position, Layers.WallMask) ? chest : muzzle.position;
    }
}
