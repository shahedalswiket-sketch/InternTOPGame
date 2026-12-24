using UnityEngine;

/// <summary>
/// One place that turns game events into sound, shake, hit-stop, particles and numbers.
/// Every part is optional, so a scene without it still plays.
/// </summary>
public static class Feedback
{
    public static void Shoot(GameObject flash, Vector3 position, Vector3 direction)
    {
        Spawn(flash, position, direction);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayShoot();
    }

    public static void Impact(GameObject effect, Vector3 position, Vector3 direction) => Spawn(effect, position, direction);

    public static void PlayerHit(Vector3 position, float amount)
    {
        Popup(position, amount, new Color(1f, 0.3f, 0.3f));
        Shake(0.18f, 0.25f);
        HitStop(0.05f);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayPlayerHit();
    }

    public static void EnemyHit(Vector3 position, float amount)
    {
        Popup(position, amount, Color.white);
        Shake(0.05f, 0.05f);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayEnemyHit();
    }

    public static void EnemyDeath(Vector3 position)
    {
        Shake(0.12f, 0.15f);
        HitStop(0.04f);
        if (EffectLibrary.Instance != null) Spawn(EffectLibrary.Instance.enemyDeath, position + Vector3.up, Vector3.up);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayEnemyDeath();
    }

    public static void Trap(GameObject effect, Vector3 position)
    {
        Spawn(effect, position, Vector3.up);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayTrap();
    }

    public static void UpgradePicked(Vector3 position)
    {
        if (EffectLibrary.Instance != null) Spawn(EffectLibrary.Instance.upgradePickup, position + Vector3.up, Vector3.up);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayUpgrade();
    }

    public static void BossShoot()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayShoot();
    }

    public static void Slam(GameObject effect, Vector3 position)
    {
        Spawn(effect, position + Vector3.up * 0.2f, Vector3.up);
        Shake(0.3f, 0.4f);
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySlam();
    }

    private static void Shake(float time, float strength)
    {
        if (CameraFollow.Instance != null) CameraFollow.Instance.Shake(time, strength);
    }

    private static void HitStop(float time)
    {
        if (HitStopManager.Instance != null) HitStopManager.Instance.Play(time);
    }

    private static void Popup(Vector3 position, float amount, Color color)
    {
        if (DamagePopupSpawner.Instance != null) DamagePopupSpawner.Instance.Spawn(position, amount, color);
    }

    private static void Spawn(GameObject effect, Vector3 position, Vector3 direction)
    {
        if (effect == null) return;
        GameObject instance = Object.Instantiate(effect, position, Quaternion.LookRotation(direction));
        Object.Destroy(instance, 2f);
    }
}
