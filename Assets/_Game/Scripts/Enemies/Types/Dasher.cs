using UnityEngine;

// saves the player position, waits, then dashes to it
public class Dasher : Enemy
{
    private enum Phase { Approach, Windup, Dash, Recover }

    public Telegraph linePrefab;

    private Phase phase = Phase.Approach;
    private float timer;
    private Vector3 dashDirection;
    private Telegraph line;

    protected override void Tick(float deltaTime)
    {
        timer -= deltaTime;

        switch (phase)
        {
            case Phase.Approach:
                State = EnemyState.Chase;
                if (ToTarget().magnitude <= stats.dashRange && HasLineOfSight()) BeginWindup();
                else WalkToTarget(stats.moveSpeed);
                break;

            case Phase.Windup:
                State = EnemyState.Attack;
                if (timer <= 0f) BeginDash();
                break;

            case Phase.Dash:
                desiredVelocity = dashDirection * stats.dashSpeed;
                if (timer <= 0f || !IsClear(dashDirection, 0.3f)) BeginRecover();
                break;

            case Phase.Recover:
                State = EnemyState.Idle;
                if (timer <= 0f) phase = Phase.Approach;
                break;
        }
    }

    private void BeginWindup()
    {
        phase = Phase.Windup;
        // uncomment to see in the Console: dasher is about to dash
        // Debug.Log(name + " getting ready to dash");
        timer = stats.dashWindup;
        Vector3 toSavedPosition = ToTarget();
        dashDirection = toSavedPosition.normalized;
        Face(dashDirection);
        visual.SetWindup(true);
        line = Telegraph.Line(linePrefab, transform.position, dashDirection,
            toSavedPosition.magnitude, StandardBody.Radius * 2f, stats.dashWindup);
        dashTime = toSavedPosition.magnitude / stats.dashSpeed;
    }

    private float dashTime;

    private void BeginDash()
    {
        phase = Phase.Dash;
        // uncomment to see in the Console
        // Debug.Log(name + " dash!");
        timer = dashTime;
        visual.SetWindup(false);
        visual.SetDashing(true);
    }

    private void BeginRecover()
    {
        phase = Phase.Recover;
        timer = stats.dashRecover;
        visual.SetDashing(false);
    }

    protected override void Die()
    {
        if (line != null) Destroy(line.gameObject);
        base.Die();
    }
}
