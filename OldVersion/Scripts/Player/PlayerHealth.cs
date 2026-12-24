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
    public Animator animator;    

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
                bodyRenderer.enabled = Mathf.PingPong(Time.time * 10f, 1f) > 0.5f; // quick flash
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

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayHit();
        if (animator != null)
            animator.SetTrigger("Hit");
        if (DamagePopupSpawner.Instance != null)
            DamagePopupSpawner.Instance.Spawn(transform.position, amount);
        if (CameraFollow.Instance != null)
            CameraFollow.Instance.Shake(0.08f, 0.08f);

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
        if (animator != null)
            animator.SetTrigger("Death");
        //need cheack here -=----------------------------------------------------------
     
        OnDied?.Invoke();
    }
}