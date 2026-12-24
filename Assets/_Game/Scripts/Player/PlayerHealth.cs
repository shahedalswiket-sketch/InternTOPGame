using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public CharacterVisual visual;

    public float MaxHP { get; private set; }
    public float CurrentHP { get; private set; }
    public bool IsDead { get; private set; }
    public bool IsInvincible => invulnerable || iFrameTimer > 0f;

    public event Action<float, float> OnHealthChanged;
    public event Action OnDamaged;
    public event Action OnDied;

    private float iFrameDuration;
    private float iFrameTimer;
    private bool invulnerable;

    public void Setup(PlayerStats stats)
    {
        MaxHP = stats.maxHP;
        CurrentHP = MaxHP;
        iFrameDuration = stats.iFrameDuration;
        OnHealthChanged?.Invoke(CurrentHP, MaxHP);
    }

    private void Update()
    {
        if (iFrameTimer <= 0f) return;
        iFrameTimer -= Time.deltaTime;
        bool tinted = iFrameTimer > 0f && Mathf.Repeat(iFrameTimer, 0.16f) > 0.08f;
        visual.SetTint(tinted ? new Color(1f, 0.35f, 0.35f) : Color.white);
    }

    public void TakeDamage(float amount)
    {
        if (IsDead || IsInvincible || amount <= 0f) return;

        CurrentHP = Mathf.Max(0f, CurrentHP - amount);
        iFrameTimer = iFrameDuration;

        OnHealthChanged?.Invoke(CurrentHP, MaxHP);
        OnDamaged?.Invoke();

        Feedback.PlayerHit(transform.position, amount);
        // uncomment to see in the Console: shows the damage and the HP left
        // Debug.Log("Player hit -" + amount + "  HP: " + CurrentHP + "/" + MaxHP);

        if (CurrentHP <= 0f) Die();
        else visual.PlayHit();
    }

    public void ApplyHealthUpgrade(float amount)
    {
        MaxHP += amount;
        CurrentHP = MaxHP;
        OnHealthChanged?.Invoke(CurrentHP, MaxHP);
    }

    public void SetInvulnerable(bool value) => invulnerable = value;

    private void Die()
    {
        IsDead = true;
        // uncomment to see in the Console
        // Debug.Log("Player died");
        iFrameTimer = 0f;
        visual.SetTint(Color.white);
        visual.PlayDeath();
        OnDied?.Invoke();
    }
}
