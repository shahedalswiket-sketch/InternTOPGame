using UnityEngine;

public class Tank : Enemy
{
    public float moveSpeed = 1.5f; // slower than MeleeChaser

    protected override void Tick()
    {
        if (player == null) return;

        state = EnemyState.Chase;

        Vector3 dir = player.position - transform.position;
        dir.y = 0f;
        dir.Normalize();

        Vector3 vel = rb.linearVelocity;
        vel.x = dir.x * moveSpeed;
        vel.z = dir.z * moveSpeed;
        rb.linearVelocity = vel;

        transform.forward = dir;
    }
}
