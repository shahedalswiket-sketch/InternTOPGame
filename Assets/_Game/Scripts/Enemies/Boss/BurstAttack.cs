using UnityEngine;

/// <summary>Attack 1: rings of bullets in every direction. Dodge through the gaps or hide behind walls.</summary>
public class BurstAttack : BossAttack
{
    public Projectile projectilePrefab;
    public int bulletsPerRing = 14;
    public int rings = 3;
    public float timeBetweenRings = 0.45f;
    public float bulletSpeed = 7f;

    private int ringsLeft;
    private float timer;

    protected override void ShowTelegraph(Vector3 toPlayer) =>
        telegraph = Telegraph.Circle(telegraphPrefab, transform.position, 2f, windupTime);

    protected override void Strike()
    {
        ringsLeft = rings;
        timer = 0f;
    }

    protected override Vector3 TickStrike(float deltaTime)
    {
        timer -= deltaTime;
        if (timer <= 0f)
        {
            FireRing();
            ringsLeft--;
            timer = timeBetweenRings;
            if (ringsLeft <= 0) Finish();
        }
        return Vector3.zero;
    }

    private void FireRing()
    {
        float step = 360f / bulletsPerRing;
        float offset = ringsLeft % 2 == 0 ? step * 0.5f : 0f; // odd rings fill the gaps
        Vector3 center = transform.position + Vector3.up;
        for (int i = 0; i < bulletsPerRing; i++)
        {
            Vector3 direction = Quaternion.Euler(0f, step * i + offset, 0f) * Vector3.forward;
            ProjectilePool.Instance.Fire(projectilePrefab, center + direction * 1.3f, direction, bulletSpeed, damage);
        }
        boss.Visual.PlayAttack();
        Feedback.BossShoot();
    }
}
