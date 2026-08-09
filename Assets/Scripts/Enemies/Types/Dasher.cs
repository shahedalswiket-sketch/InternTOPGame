using UnityEngine;

public class Dasher : Enemy
{
    private enum DasherPhase { Approach, Telegraph, Dash, Recover }

    [Header("Dasher Behaviour")]
    public float approachDistance = 5f; // stop at this range from the player
    public float approachSpeed = 3f;
    public float telegraphDuration = 1f; // GDD: ~1 second pause before dashing
    public float dashSpeed = 14f;
    public float dashDuration = 0.4f;
    public float recoverDuration = 0.6f;

    private DasherPhase phase = DasherPhase.Approach;
    private float phaseTimer;
    private Vector3 savedDirection;

    protected override void Tick()
    {
        if (player == null) return;

        switch (phase)
        {
            case DasherPhase.Approach:
                DoApproach();
                break;
            case DasherPhase.Telegraph:
                DoTelegraph();
                break;
            case DasherPhase.Dash:
                DoDash();
                break;
            case DasherPhase.Recover:
                DoRecover();
                break;
        }
    }

    private void DoApproach()
    {
        state = EnemyState.Chase;

        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f;
        float distance = toPlayer.magnitude;
        Vector3 dir = toPlayer.normalized;

        Vector3 vel = rb.linearVelocity;

        if (distance > approachDistance)
        {
            vel.x = dir.x * approachSpeed;
            vel.z = dir.z * approachSpeed;
            transform.forward = dir;
        }
        else
        {
            vel.x = 0f;
            vel.z = 0f;
            phase = DasherPhase.Telegraph;
            phaseTimer = telegraphDuration;
            savedDirection = dir; // save player's position/direction NOW - dash will use this
        }

        rb.linearVelocity = vel;
    }

    private void DoTelegraph()
    {
        state = EnemyState.Attack;
        // TODO week 3: play a wind-up animation/VFX here so the dash is readable/telegraphed

        Vector3 vel = rb.linearVelocity;
        vel.x = 0f;
        vel.z = 0f;
        rb.linearVelocity = vel;

        phaseTimer -= Time.deltaTime;
        if (phaseTimer <= 0f)
        {
            phase = DasherPhase.Dash;
            phaseTimer = dashDuration;
        }
    }

    private void DoDash()
    {
        Vector3 vel = rb.linearVelocity;
        vel.x = savedDirection.x * dashSpeed;
        vel.z = savedDirection.z * dashSpeed;
        rb.linearVelocity = vel;

        phaseTimer -= Time.deltaTime;
        if (phaseTimer <= 0f)
        {
            phase = DasherPhase.Recover;
            phaseTimer = recoverDuration;
        }
    }

    private void DoRecover()
    {
        state = EnemyState.Chase;

        Vector3 vel = rb.linearVelocity;
        vel.x = 0f;
        vel.z = 0f;
        rb.linearVelocity = vel;

        phaseTimer -= Time.deltaTime;
        if (phaseTimer <= 0f)
            phase = DasherPhase.Approach;
    }
}
