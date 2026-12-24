using UnityEngine;

/// <summary>Level 20 boss. Walks at the player and cycles through its 3 attacks, each with a warning first.</summary>
public class Boss : Enemy
{
    [Tooltip("The 3 attack components on this object.")]
    public BossAttack[] attacks;
    public float timeBetweenAttacks = 2f;
    public float stopDistance = 3f;

    private BossAttack current;
    private int lastIndex = -1;
    private float restTimer;

    public Player Player => Target;
    public CharacterVisual Visual => visual;

    public override void Init(Player target, float statMultiplier, PathField pathField)
    {
        base.Init(target, statMultiplier, pathField);
        restTimer = timeBetweenAttacks;
        foreach (BossAttack attack in attacks) attack.Setup(this);
    }

    protected override void Tick(float deltaTime)
    {
        if (current != null)
        {
            State = EnemyState.Attack;
            desiredVelocity = current.Tick(deltaTime);
            Face(current.FacingDirection);
            if (current.IsFinished)
            {
                current = null;
                restTimer = timeBetweenAttacks;
            }
            return;
        }

        State = EnemyState.Chase;
        if (ToTarget().magnitude > stopDistance) WalkToTarget(stats.moveSpeed);
        else Face(ToTarget());

        restTimer -= deltaTime;
        if (restTimer <= 0f) StartAttack(PickAttack());
    }

    // Any attack except the previous one, so the fight never repeats itself back to back.
    private int PickAttack()
    {
        int index = Random.Range(0, attacks.Length - (lastIndex >= 0 ? 1 : 0));
        if (lastIndex >= 0 && index >= lastIndex) index++;
        return index;
    }

    private void StartAttack(int index)
    {
        lastIndex = index;
        current = attacks[index];
        current.Begin(ToTarget());
    }

    public bool PathIsClear(Vector3 direction, float distance) => IsClear(direction, distance);

    protected override void Die()
    {
        if (current != null) current.Abort();
        base.Die();
    }

    protected override float ContactDamage =>
        current is ChargeAttack charge && charge.IsCharging ? charge.damage : base.ContactDamage;
}
