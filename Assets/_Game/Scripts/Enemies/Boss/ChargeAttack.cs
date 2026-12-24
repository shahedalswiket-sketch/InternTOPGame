using UnityEngine;

/// <summary>Attack 2: marks a lane on the floor, then charges down it.</summary>
public class ChargeAttack : BossAttack
{
    public float chargeSpeed = 15f;
    public float chargeDistance = 14f;

    public bool IsCharging { get; private set; }
    private float timeLeft;

    protected override void ShowTelegraph(Vector3 toPlayer) =>
        telegraph = Telegraph.Line(telegraphPrefab, transform.position, toPlayer.normalized,
            chargeDistance, StandardBody.Radius * 4f, windupTime);

    protected override void Strike()
    {
        IsCharging = true;
        timeLeft = chargeDistance / chargeSpeed;
        boss.Visual.SetDashing(true);
    }

    protected override Vector3 TickStrike(float deltaTime)
    {
        timeLeft -= deltaTime;
        if (timeLeft <= 0f || !boss.PathIsClear(FacingDirection, 0.4f))
        {
            StopCharge();
            Finish();
            return Vector3.zero;
        }
        return FacingDirection * chargeSpeed;
    }

    public override void Abort()
    {
        base.Abort();
        StopCharge();
    }

    private void StopCharge()
    {
        IsCharging = false;
        boss.Visual.SetDashing(false);
    }
}
