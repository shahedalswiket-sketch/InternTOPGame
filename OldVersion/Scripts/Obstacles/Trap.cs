using UnityEngine;

public enum TrapType { Floor, Wall }

[RequireComponent(typeof(Collider))]
public class Trap : Obstacle
{
    [Header("Type")]
    public TrapType trapType = TrapType.Floor;

    [Header("Damage")]
    public float damage = 1f;

    [Header("VFX (optional - Week 3)")]
    public GameObject triggerVfxPrefab;

    [Header("Floor Trap - periodic activation")]
    public float activeDuration = 0.5f;   
    public float inactiveDuration = 1.5f; 
    private float timer;
    private bool isActive;

    [Header("Wall Trap - triggered by proximity/contact")]
    public float cooldownAfterTrigger = 1f; 
    private float cooldownTimer;

    private void Awake()
    {
        gameObject.tag = "Trap"; 
        isActive = trapType == TrapType.Wall;
    }

    private void Update()
    {
        if (trapType == TrapType.Floor)
        {
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                isActive = !isActive;
                timer = isActive ? activeDuration : inactiveDuration;
                
            }
        }

        if (cooldownTimer > 0f)
            cooldownTimer -= Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        TryDamage(other);
    }

    private void OnTriggerStay(Collider other)
    {
        
        if (trapType == TrapType.Floor)
            TryDamage(other);
    }

    private void TryDamage(Collider other)
    {
        if (!isActive || cooldownTimer > 0f) return;
        if (!other.CompareTag("Player")) return;

        TriggerDamage(other);
    }

    public void TriggerDamage(Collider other)
    {
        PlayerHealth ph = other.GetComponent<PlayerHealth>();
        if (ph != null)
            ph.TakeDamage(damage);

        cooldownTimer = cooldownAfterTrigger;

        if (triggerVfxPrefab != null)
            Instantiate(triggerVfxPrefab, transform.position, Quaternion.identity);
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayTrapTrigger();
    }
}