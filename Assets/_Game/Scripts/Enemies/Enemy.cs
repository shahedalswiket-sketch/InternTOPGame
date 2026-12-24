using System;
using UnityEngine;

public enum EnemyState { Idle, Chase, Attack, Dead }

/// <summary>
/// Base class for all minions and the boss: health, contact damage, a small state machine
/// and movement that steers around walls. Each type only decides what to do in Tick().
/// </summary>
[RequireComponent(typeof(StandardBody))]
public abstract class Enemy : MonoBehaviour
{
    public EnemyStats stats;
    public CharacterVisual visual;

    public EnemyState State { get; protected set; } = EnemyState.Idle;
    public float MaxHP { get; private set; }
    public float CurrentHP { get; private set; }

    public event Action<Enemy> OnDied;
    public event Action<float, float> OnHealthChanged;

    protected Rigidbody Body { get; private set; }
    protected Player Target { get; private set; }
    protected float Multiplier { get; private set; } = 1f;

    protected Vector3 desiredVelocity;
    private Vector3 facing = Vector3.back;
    private float bodyRadius;
    private PathField paths;

    /// <summary>Called by the spawner right after the enemy is created.</summary>
    public virtual void Init(Player target, float statMultiplier, PathField pathField)
    {
        Target = target;
        Multiplier = statMultiplier;
        MaxHP = stats.ScaledHP(statMultiplier);
        CurrentHP = MaxHP;
        Body = GetComponent<Rigidbody>();
        bodyRadius = GetComponent<StandardBody>().WorldRadius;
        paths = pathField;
        State = EnemyState.Chase;
    }

    private void FixedUpdate()
    {
        if (State == EnemyState.Dead || Target == null) return;

        desiredVelocity = Vector3.zero;
        if (Target.Health.IsDead) State = EnemyState.Idle;
        else Tick(Time.fixedDeltaTime);

        Body.linearVelocity = desiredVelocity;
        visual.SetMovement(desiredVelocity / Mathf.Max(0.1f, stats.moveSpeed));
        Quaternion look = Quaternion.LookRotation(facing);
        Body.MoveRotation(Quaternion.RotateTowards(Body.rotation, look, 720f * Time.fixedDeltaTime));
    }

    protected abstract void Tick(float deltaTime);

    // ---- Helpers for the enemy types -------------------------------------------------

    protected Vector3 ToTarget()
    {
        Vector3 offset = Target.transform.position - transform.position;
        offset.y = 0f;
        return offset;
    }

    protected void Face(Vector3 direction)
    {
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.001f) facing = direction.normalized;
    }

    /// <summary>Walks to the player: straight when the way is clear, around walls when it is not.</summary>
    protected void WalkToTarget(float speed)
    {
        desiredVelocity = paths.Direction(transform.position, Target.transform.position, bodyRadius) * speed;
        Face(desiredVelocity);
    }

    protected bool HasLineOfSight()
    {
        Vector3 up = Vector3.up * StandardBody.Radius * 2f;
        return !Physics.Linecast(transform.position + up, Target.transform.position + up, Layers.WallMask);
    }

    protected bool IsClear(Vector3 direction, float distance)
    {
        Vector3 origin = transform.position + Vector3.up * StandardBody.Height * 0.5f;
        return !Physics.SphereCast(origin, bodyRadius * 0.9f, direction, out _, distance, Layers.WallMask);
    }

    // ---- Damage ----------------------------------------------------------------------

    public virtual void TakeDamage(float amount)
    {
        if (State == EnemyState.Dead) return;

        CurrentHP = Mathf.Max(0f, CurrentHP - amount);
        OnHealthChanged?.Invoke(CurrentHP, MaxHP);
        Feedback.EnemyHit(transform.position, amount);

        if (CurrentHP <= 0f) Die();
        else visual.FlashHit();
    }

    protected virtual void Die()
    {
        State = EnemyState.Dead;
        Body.linearVelocity = Vector3.zero;
        Body.isKinematic = true;
        GetComponent<Collider>().enabled = false;
        visual.PlayDeath();
        Feedback.EnemyDeath(transform.position);
        OnDied?.Invoke(this);
        Destroy(gameObject, 1.2f);
    }

    protected virtual float ContactDamage => stats.contactDamage;

    private void OnCollisionStay(Collision collision)
    {
        if (State == EnemyState.Dead) return;
        if (collision.collider.TryGetComponent(out PlayerHealth health) && !health.IsInvincible && !health.IsDead)
        {
            visual.PlayAttack();
            health.TakeDamage(ContactDamage);
        }
    }
}
