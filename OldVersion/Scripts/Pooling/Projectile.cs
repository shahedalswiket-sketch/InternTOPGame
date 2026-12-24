using UnityEngine;

public class Projectile : MonoBehaviour
{
    public Vector2 direction;
    public float damage = 1f;
    public float speed = 12f;
    public float lifetime = 3f;

    [Tooltip("false = fired by the Player (hurts enemies). true = fired by an Enemy (hurts the player).")]
    public bool isEnemyProjectile = false;

    [Header("VFX (optional - Week 3)")]
    public GameObject impactVfxPrefab;

    private float timer;
    private ObjectPool<Projectile> pool;

    public void Init(ObjectPool<Projectile> owningPool)
    {
        pool = owningPool;
    }

    private void OnEnable()
    {
        timer = 0f;
    }

    private void Update()
    {
        Vector3 move = new Vector3(direction.x, 0f, direction.y) * speed * Time.deltaTime;
        transform.position += move;

        timer += Time.deltaTime;
        if (timer >= lifetime)
            ReturnToPool();
    }

    private void OnTriggerEnter(Collider other)
    {
        OnHit(other);
    }

    public void OnHit(Collider other)
    {
        if (other.CompareTag("Wall"))
        {
            SpawnImpactVfx();
            ReturnToPool();
            return;
        }

        if (!isEnemyProjectile && other.CompareTag("Enemy"))
        {
            Enemy enemy = other.GetComponent<Enemy>();
            if (enemy != null) enemy.TakeDamage(damage);
            SpawnImpactVfx();
            ReturnToPool();
        }
        else if (isEnemyProjectile && other.CompareTag("Player"))
        {
            PlayerHealth ph = other.GetComponent<PlayerHealth>();
            if (ph != null) ph.TakeDamage(damage);
            SpawnImpactVfx();
            ReturnToPool();
        }
    }

    private void SpawnImpactVfx()
    {
        if (impactVfxPrefab != null)
            Instantiate(impactVfxPrefab, transform.position, Quaternion.identity);
    }

    private void ReturnToPool()
    {
        if (pool != null) pool.Return(this);
        else gameObject.SetActive(false);
    }
}