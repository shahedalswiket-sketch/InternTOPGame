using UnityEngine;

public class Boss : Enemy
{
    [Header("Movement")]
    public float moveSpeed = 2f;
    public float keepDistance = 4f; 

    [Header("Attacks - drag the 3 AttackPattern children here")]
    public AttackPattern[] attackPatterns;
    public float timeBetweenAttacks = 3f;

    private float attackTimer;
    private int lastPatternIndex = -1;

    protected override void Awake()
    {
        base.Awake();

        foreach (AttackPattern pattern in attackPatterns)
            pattern.Setup(this, null); 
    }

    protected override void Start()
    {
        base.Start();

        foreach (AttackPattern pattern in attackPatterns)
            pattern.Setup(this, player);

        attackTimer = timeBetweenAttacks;
    }

    protected override void Tick()
    {
        if (player == null) return;

        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f;
        float distance = toPlayer.magnitude;
        Vector3 dir = toPlayer.normalized;

        Vector3 vel = rb.linearVelocity;

        if (distance > keepDistance)
        {
            state = EnemyState.Chase;
            vel.x = dir.x * moveSpeed;
            vel.z = dir.z * moveSpeed;
        }
        else
        {
            state = EnemyState.Attack;
            vel.x = 0f;
            vel.z = 0f;
        }

        rb.linearVelocity = vel;
        transform.forward = dir;

        attackTimer -= Time.deltaTime;
        if (attackTimer <= 0f && attackPatterns.Length > 0)
        {
            PickAndExecuteAttack();
            attackTimer = timeBetweenAttacks;
        }
    }

    private void PickAndExecuteAttack()
    {
        int index;
        do
        {
            index = Random.Range(0, attackPatterns.Length);
        } while (attackPatterns.Length > 1 && index == lastPatternIndex);

        lastPatternIndex = index;
        attackPatterns[index].Execute();
    }

    protected override void Die()
    {
        base.Die(); 
        GameManager.Instance?.WinGame();
    }
}