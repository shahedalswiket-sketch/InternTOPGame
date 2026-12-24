using UnityEngine;

public abstract class Trap : Obstacle
{
    public float damage = 1f;
    public GameObject triggerEffect;

    protected void Hurt(Collider other)
    {
        if (other.TryGetComponent(out PlayerHealth health)) health.TakeDamage(damage);
    }
}
