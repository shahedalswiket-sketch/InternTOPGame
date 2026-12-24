using UnityEngine;

public class RifleEnemy : Enemy
{
    [Header("Ranged Behaviour")]
    public float preferredDistance = 12f; // long ????? need cheak -_-
    public float moveSpeed = 1.5f;
    public float fireInterval = 3f;       // slower ? _-_

    [Header("Projectile Setup")]
    public Projectile projectilePrefab;
    public float projectileSpeed = 14f;
    public float projectileDamage = 2f;   // harder shotgun 
    public int poolPrewarm = 5;

    private float fireTimer;
    private ObjectPool<Projectile> pool;

    protected override void Awake()
    {
        base.Awake();
        if (projectilePrefab != null)
            pool = new ObjectPool<Projectile>(projectilePrefab, poolPrewarm, null);
    }

    protected override void Tick()
    {
        if (player == null) return;

        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f;
        float distance = toPlayer.magnitude;
        Vector3 dir = toPlayer.normalized;

        Vector3 vel = rb.linearVelocity;

        if (distance > preferredDistance)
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

        fireTimer -= Time.deltaTime;
        if (fireTimer <= 0f && HasLineOfSight())
        {
            Fire(new Vector2(dir.x, dir.z));
            fireTimer = fireInterval;
        }
    }

    private bool HasLineOfSight()
    {
        Vector3 origin = transform.position + Vector3.up * 0.5f;
        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f;
        float distance = toPlayer.magnitude;

        if (Physics.Raycast(origin, toPlayer.normalized, out RaycastHit hit, distance))
            return hit.collider.CompareTag("Player");

        return true;
    }

    private void Fire(Vector2 direction)
    {
        if (pool == null) return;

        Projectile p = pool.Get();
        p.Init(pool);
        p.direction = direction;
        p.damage = projectileDamage;
        p.speed = projectileSpeed;
        p.isEnemyProjectile = true;
        p.transform.position = transform.position + new Vector3(direction.x, 0f, direction.y);
        p.transform.rotation = Quaternion.identity;
    }
}