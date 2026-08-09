using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Wall : Obstacle
{
    private void Awake()
    {
        gameObject.tag = "Wall"; // make sure the "Wall" tag exists in Tag Manager first
    }

    // A solid (non-trigger) Collider on the Wall already blocks movement automatically
    // via Unity physics (Player/Enemy Rigidbody bumps into it). This method is a hook for
    // future extensions (e.g. a destructible wall reacting to something pushing it).
    public void BlockMovement()
    {
    }

    // Bullets are trigger colliders (Projectile), so a bullet hitting this Wall's collider
    // fires OnTriggerEnter on the Projectile side - see Projectile.OnHit(), which checks
    // for the "Wall" tag and destroys the bullet. This method is a hook for future use
    // (e.g. a wall that only blocks certain bullet types).
    public void BlockBullets()
    {
    }
}
