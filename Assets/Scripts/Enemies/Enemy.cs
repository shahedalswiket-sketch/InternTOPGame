using UnityEngine;

public enum EnemyState { Idle, Chase, Attack, Dead }

[RequireComponent(typeof(Rigidbody))]
public abstract class Enemy : MonoBehaviour
{
    [Header("Stats")]
    public float hp = 3f;
    public EnemyState state = EnemyState.Idle;

    [Header("Contact Damage")]
    public float contactDamage = 1f;

    protected Rigidbody rb;
    protected Transform player;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        gameObject.tag = "Enemy"; // make sure the "Enemy" tag exists in Tag Manager first
    }

    protected virtual void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;
    }

    protected virtual void Update()
    {
        if (state == EnemyState.Dead) return;
        Tick();
    }

    // Each enemy type implements its own per-frame behaviour here (movement, attacks...)
    protected abstract void Tick();

    public virtual void TakeDamage(float amount)
    {
        if (state == EnemyState.Dead) return;

        hp -= amount;
        if (hp <= 0f)
            Die();
    }

    protected virtual void Die()
    {
        state = EnemyState.Dead;
        // TODO week 2: play death animation/VFX/SFX, notify WaveSpawner.OnWaveCleared() check
        Destroy(gameObject, 0.1f);
    }

    protected virtual void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth ph = collision.gameObject.GetComponent<PlayerHealth>();
            if (ph != null)
                ph.TakeDamage(contactDamage);
        }
    }
}
