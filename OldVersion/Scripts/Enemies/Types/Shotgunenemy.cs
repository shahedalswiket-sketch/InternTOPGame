using UnityEngine;

public class ShotgunEnemy : Enemy
{
    [Header("Mid-Range Behaviour")]
    public float preferredDistance = 5f; // shoot 
    public float moveSpeed = 2.5f;
    public float fireInterval = 2f;

    [Header("Shotgun Spread")]
    public int pelletCount = 4;
    public float spreadAngle = 25f;
    public float pelletDamage = 1f;
    public float projectileSpeed = 10f;

    [Header("Projectile Setup")]
    public Projectile projectilePrefab;
    public int poolPrewarm = 10;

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
        if (fireTimer <= 0f && distance <= preferredDistance && HasLineOfSight())
        {
            FireSpread(new Vector2(dir.x, dir.z));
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

    private void FireSpread(Vector2 aimDirection)
    {
        if (pool == null) return;

        float baseAngle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;
        float startOffset = -(spreadAngle * (pelletCount - 1)) / 2f;

        for (int i = 0; i < pelletCount; i++)
        {
            float angle = baseAngle + startOffset + spreadAngle * i;
            Vector2 pelletDir = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));

            Projectile p = pool.Get();
            p.Init(pool);
            p.direction = pelletDir;
            p.damage = pelletDamage;
            p.speed = projectileSpeed;
            p.isEnemyProjectile = true;
            p.transform.position = transform.position + new Vector3(pelletDir.x, 0f, pelletDir.y) * 0.5f;
            p.transform.rotation = Quaternion.identity;
        }
    }
}