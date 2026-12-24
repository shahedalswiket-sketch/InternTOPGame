using UnityEngine;

/// <summary>Keeps its distance and fires one slow projectile at fixed intervals.</summary>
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
        // Random first delay so a group does not shoot in one volley.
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
        Vector3 origin = transform.position + toTarget.normalized * 0.7f + Vector3.up * muzzle.localPosition.y;
        ProjectilePool.Instance.Fire(projectilePrefab, origin, toTarget.normalized,
            stats.projectileSpeed, stats.projectileDamage);
        visual.PlayAttack();
    }
}
