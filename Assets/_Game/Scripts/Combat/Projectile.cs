using UnityEngine;

/// <summary>A pooled bullet. The prefab's layer decides who it can hit.</summary>
[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public class Projectile : MonoBehaviour
{
    public float lifetime = 4f;
    public GameObject impactPrefab;

    public Projectile Prefab { get; set; }
    public bool InFlight { get; private set; }

    private Rigidbody body;
    private TrailRenderer[] trails;
    private Vector3 velocity;
    private float damage;
    private float timeLeft;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        trails = GetComponentsInChildren<TrailRenderer>(true);
    }

    public void Launch(Vector3 position, Vector3 direction, float speed, float damageAmount)
    {
        transform.SetPositionAndRotation(position, Quaternion.LookRotation(direction));
        body.position = position;
        velocity = direction.normalized * speed;
        damage = damageAmount;
        timeLeft = lifetime;
        InFlight = true;
        foreach (TrailRenderer trail in trails) trail.Clear();
    }

    private void FixedUpdate()
    {
        if (!InFlight) return;
        body.MovePosition(body.position + velocity * Time.fixedDeltaTime);
        timeLeft -= Time.fixedDeltaTime;
        if (timeLeft <= 0f) Finish(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!InFlight) return; // already hit something this step

        if (other.TryGetComponent(out Enemy enemy))
        {
            if (enemy.State == EnemyState.Dead) return;
            enemy.TakeDamage(damage);
        }
        else if (other.TryGetComponent(out PlayerHealth health))
        {
            health.TakeDamage(damage);
        }

        Finish(true);
    }

    private void Finish(bool showImpact)
    {
        InFlight = false;
        if (showImpact) Feedback.Impact(impactPrefab, transform.position, -velocity);
        ProjectilePool.Instance.Return(this);
    }

    public void Cancel() => InFlight = false;
}
