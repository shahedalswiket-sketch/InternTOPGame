using UnityEngine;

public abstract class BossAttack : MonoBehaviour
{
    public float windupTime = 1f;
    public float damage = 2f;
    public Telegraph telegraphPrefab;

    public bool IsFinished { get; private set; }
    public Vector3 FacingDirection { get; protected set; }

    protected Boss boss;
    protected Telegraph telegraph;
    private float windup;
    private bool striking;

    public void Setup(Boss owner) => boss = owner;

    public void Begin(Vector3 toPlayer)
    {
        IsFinished = false;
        striking = false;
        windup = windupTime;
        FacingDirection = toPlayer.normalized;
        boss.Visual.SetWindup(true);
        ShowTelegraph(toPlayer);
    }

    public Vector3 Tick(float deltaTime)
    {
        if (!striking)
        {
            windup -= deltaTime;
            if (windup > 0f) return Vector3.zero;
            striking = true;
            boss.Visual.SetWindup(false);
            Strike();
        }
        return TickStrike(deltaTime);
    }

    public virtual void Abort()
    {
        if (telegraph != null) Destroy(telegraph.gameObject);
    }

    protected void Finish() => IsFinished = true;

    protected abstract void ShowTelegraph(Vector3 toPlayer);
    protected abstract void Strike();
    protected abstract Vector3 TickStrike(float deltaTime);
}
