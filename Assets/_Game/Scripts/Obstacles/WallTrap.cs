using UnityEngine;

// shoots when the player is in front of it
public class WallTrap : Trap
{
    public float range = 8f;
    public float warningTime = 0.5f;
    public float cooldown = 2f;
    public float dartSpeed = 11f;
    public Projectile dartPrefab;
    public Transform muzzle;
    public Renderer warningLight;

    private float warning = -1f;
    private float rest;
    private MaterialPropertyBlock block;

    private void Start()
    {
        if (!Application.isPlaying) return;
        block = new MaterialPropertyBlock();
        SetLight(false);
    }

    private void FixedUpdate()
    {
        if (warning >= 0f)
        {
            warning -= Time.fixedDeltaTime;
            if (warning < 0f) Shoot();
            return;
        }

        rest -= Time.fixedDeltaTime;
        if (rest <= 0f && PlayerInFront())
        {
            warning = warningTime;
            SetLight(true);
        }
    }

    private bool PlayerInFront() =>
        Physics.SphereCast(muzzle.position, 0.3f, transform.forward, out RaycastHit hit, range,
            (1 << Layers.Player) | Layers.WallMask) && hit.collider.gameObject.layer == Layers.Player;

    private void Shoot()
    {
        rest = cooldown;
        // uncomment to see in the Console
        // Debug.Log(name + " shot a dart");
        SetLight(false);
        ProjectilePool.Instance.Fire(dartPrefab, muzzle.position, transform.forward, dartSpeed, damage);
        Feedback.Trap(triggerEffect, muzzle.position);
    }

    private void SetLight(bool on)
    {
        block.SetColor("_BaseColor", on ? new Color(1f, 0.15f, 0.1f) : new Color(0.3f, 0.3f, 0.35f));
        warningLight.SetPropertyBlock(block);
    }
}
