using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Stats")]
    public float maxHP = 10f;
    public float currentHP;

    [Header("I-Frames")]
    public float iframeDuration = 0.5f;
    private float iframeTimer;

    [Header("Feedback")]
    public Renderer bodyRenderer;

    public bool IsInvincible => iframeTimer > 0f;
    public bool IsDead { get; private set; }

    public System.Action<float, float> OnHealthChanged;
    public System.Action OnDied;

    private void Awake()
    {
        currentHP = maxHP;
    }

    private void Update()
    {
        if (iframeTimer > 0f)
        {
            iframeTimer -= Time.deltaTime;
            if (bodyRenderer != null)
                bodyRenderer.enabled = Mathf.PingPong(Time.time * 10f, 1f) > 0.5f; //  flash?? Did not happen need fix -_-
        }
        else if (bodyRenderer != null)
        {
            bodyRenderer.enabled = true;
        }
    }

    public void TakeDamage(float amount)
    {
        if (IsDead || IsInvincible) return;

        currentHP = Mathf.Max(0f, currentHP - amount);
        iframeTimer = iframeDuration;

        OnHealthChanged?.Invoke(currentHP, maxHP);

        if (currentHP <= 0f)
            Die();
    }

  
    public void ApplyHealthUpgrade(float amount)
    {
        maxHP += amount;
        currentHP = maxHP;
        OnHealthChanged?.Invoke(currentHP, maxHP);
    }

    private void Die()
    {
        IsDead = true;
        OnDied?.Invoke();
    }
}
