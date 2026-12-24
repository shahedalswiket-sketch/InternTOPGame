using UnityEngine;

public class Weapon : MonoBehaviour
{
    [Header("Stats")]
    public float fireRate = 3f;    
    public int bulletCount = 1;      
    public float spreadAngle = 10f; 
    public float damage = 1f;      

    [Header("Setup")]
    public Projectile projectilePrefab;
    public Transform muzzle;
    public int poolPrewarm = 20;
    public Animator animator;
    public ParticleSystem muzzleFlash; 

    private ObjectPool<Projectile> pool;
    private float cooldownTimer;

    private void Awake()
    {
        pool = new ObjectPool<Projectile>(projectilePrefab, poolPrewarm, null);
    }

    private void Update()
    {
        if (cooldownTimer > 0f)
            cooldownTimer -= Time.deltaTime;
    }

    public void TryFire(Vector2 aimDirection)
    {
        if (cooldownTimer > 0f) return;
        Fire(aimDirection);
        cooldownTimer = 1f / fireRate;
    }

    public void Fire(Vector2 aimDirection)
    {
        if (aimDirection.sqrMagnitude < 0.01f) return;

        float baseAngle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;
        float startOffset = -(spreadAngle * (bulletCount - 1)) / 2f;

        for (int i = 0; i < bulletCount; i++)
        {
            float angle = baseAngle + startOffset + spreadAngle * i;
            Vector2 dir = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));

            Projectile p = pool.Get();
            p.Init(pool);
            p.direction = dir;
            p.damage = damage;
            p.transform.position = muzzle != null ? muzzle.position : transform.position;
            p.transform.rotation = Quaternion.identity;
        }

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayShoot();
        if (animator != null)
            animator.SetTrigger("Shoot");
        if (muzzleFlash != null)
            muzzleFlash.Play();
    }
}