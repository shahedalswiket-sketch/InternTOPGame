using UnityEngine;

// keeps distance and shoots
public class RangedShooter : Enemy
{
    public Projectile projectilePrefab;
    public Transform muzzle;

    private float fireInterval;
    private float fireTimer;

    public override void Init(Player target, float statMultiplier, PathField pathField)
    {
        base.Init(target, statMultiplier, pathField);
        fireInterval = stats.ScaledFireInterval(statMultiplier);
        // so they dont all shoot together
        fireTimer = Random.Range(0.3f, 0.6f) * fireInterval;
    }

    protected override void Tick(float deltaTime)
    {
        Vector3 toTarget = ToTarget();
        float distance = toTarget.magnitude;
        bool seesPlayer = HasLineOfSight();

        if (distance > stats.holdDistance || !seesPlayer)
        {
            State = EnemyState.Chase;
            WalkToTarget(stats.moveSpeed);
        }
        else
        {
            State = EnemyState.Attack;
            if (distance < stats.holdDistance * 0.6f && IsClear(-toTarget.normalized, 1f))
                desiredVelocity = -toTarget.normalized * stats.moveSpeed;
            Face(toTarget);
        }

        fireTimer -= deltaTime;
        if (fireTimer > 0f || !seesPlayer) return;

        fireTimer = fireInterval;
        // uncomment to see in the Console: when the shooter fires
        // Debug.Log(name + " shot at the player, distance " + distance);
        Vector3 origin = transform.position + toTarget.normalized * 0.7f + Vector3.up * muzzle.localPosition.y;
        ProjectilePool.Instance.Fire(projectilePrefab, origin, toTarget.normalized,
            stats.projectileSpeed, stats.projectileDamage);
        visual.PlayAttack();
    }
}
