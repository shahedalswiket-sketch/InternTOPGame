using UnityEngine;

public class ProjectileBurstAttack : AttackPattern
{
    public Projectile projectilePrefab;
    public int projectileCount = 8;
    public float projectileSpeed = 8f;
    public float damage = 1f;
    public int poolPrewarm = 10;

    private ObjectPool<Projectile> pool;

    private void Awake()
    {
        if (projectilePrefab != null)
            pool = new ObjectPool<Projectile>(projectilePrefab, poolPrewarm, null);
    }

    public override void Execute()
    {
        StartCoroutine(DoBurst());
    }

    private System.Collections.IEnumerator DoBurst()
    {
        
        yield return new WaitForSeconds(telegraphDuration);

        if (pool == null) yield break;

        float angleStep = 360f / projectileCount;

        for (int i = 0; i < projectileCount; i++)
        {
            float angle = i * angleStep;
            Vector2 dir = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));

            Projectile p = pool.Get();
            p.Init(pool);
            p.direction = dir;
            p.speed = projectileSpeed;
            p.damage = damage;
            p.isEnemyProjectile = true;
            p.transform.position = transform.position;
            p.transform.rotation = Quaternion.identity;
        }
    }
}