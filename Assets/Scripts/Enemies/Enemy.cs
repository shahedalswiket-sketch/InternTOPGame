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
        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezeRotationX
                        | RigidbodyConstraints.FreezeRotationZ
                        | RigidbodyConstraints.FreezePositionY;
        gameObject.tag = "Enemy"; 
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

    protected abstract void Tick();

    public virtual void TakeDamage(float amount)
    {
        if (state == EnemyState.Dead) return;

        hp -= amount;

        if (DamagePopupSpawner.Instance != null)
            DamagePopupSpawner.Instance.Spawn(transform.position, amount);
        if (CameraFollow.Instance != null)
            CameraFollow.Instance.Shake(0.05f, 0.05f);
        if (HitStopManager.Instance != null)
            HitStopManager.Instance.DoHitStop(0.03f);

        if (hp <= 0f)
            Die();
    }

    protected virtual void Die()
    {
        state = EnemyState.Dead;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayEnemyDeath();
        if (CameraFollow.Instance != null)
            CameraFollow.Instance.Shake(0.1f, 0.12f);
        if (HitStopManager.Instance != null)
            HitStopManager.Instance.DoHitStop(0.06f);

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