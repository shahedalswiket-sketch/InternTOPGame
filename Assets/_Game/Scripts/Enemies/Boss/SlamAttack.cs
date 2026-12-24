using UnityEngine;

/// <summary>Attack 3: a big circle around the boss. Get out before it fills up.</summary>
public class SlamAttack : BossAttack
{
    public float radius = 5f;
    public GameObject slamEffect;
    public float recoverTime = 0.5f;

    private float timer;

    protected override void ShowTelegraph(Vector3 toPlayer) =>
        telegraph = Telegraph.Circle(telegraphPrefab, transform.position, radius, windupTime);

    protected override void Strike()
    {
        timer = recoverTime;
        boss.Visual.PlayAttack();
        Feedback.Slam(slamEffect, transform.position);

        Vector3 offset = boss.Player.transform.position - transform.position;
        offset.y = 0f;
        if (offset.magnitude <= radius) boss.Player.Health.TakeDamage(damage);
    }

    protected override Vector3 TickStrike(float deltaTime)
    {
        timer -= deltaTime;
        if (timer <= 0f) Finish();
        return Vector3.zero;
    }
}
