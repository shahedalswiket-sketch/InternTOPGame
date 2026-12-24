using System.Collections.Generic;
using UnityEngine;

/// <summary>Reuses bullets instead of creating and destroying them. One pool per bullet prefab.</summary>
public class ProjectilePool : MonoBehaviour
{
    public static ProjectilePool Instance { get; private set; }

    [Tooltip("Created up front so the first shots do not stutter.")]
    public Projectile[] prewarmPrefabs;
    public int prewarmCount = 30;

    private readonly Dictionary<Projectile, Stack<Projectile>> free = new Dictionary<Projectile, Stack<Projectile>>();
    private readonly List<Projectile> active = new List<Projectile>();

    public int ActiveCount => active.Count;
    public int CreatedCount { get; private set; }

    private void Awake()
    {
        Instance = this;
        foreach (Projectile prefab in prewarmPrefabs)
            for (int i = 0; i < prewarmCount; i++)
                StackFor(prefab).Push(Create(prefab));
    }

    public Projectile Fire(Projectile prefab, Vector3 position, Vector3 direction, float speed, float damage)
    {
        Stack<Projectile> stack = StackFor(prefab);
        Projectile bullet = stack.Count > 0 ? stack.Pop() : Create(prefab);
        bullet.gameObject.SetActive(true);
        bullet.Launch(position, direction, speed, damage);
        active.Add(bullet);
        return bullet;
    }

    public void Return(Projectile bullet)
    {
        if (!active.Remove(bullet)) return;
        bullet.gameObject.SetActive(false);
        StackFor(bullet.Prefab).Push(bullet);
    }

    public void ReturnAll()
    {
        for (int i = active.Count - 1; i >= 0; i--)
        {
            active[i].Cancel();
            Return(active[i]);
        }
    }

    private Stack<Projectile> StackFor(Projectile prefab)
    {
        if (!free.TryGetValue(prefab, out Stack<Projectile> stack))
            free[prefab] = stack = new Stack<Projectile>();
        return stack;
    }

    private Projectile Create(Projectile prefab)
    {
        Projectile bullet = Instantiate(prefab, transform);
        bullet.Prefab = prefab;
        bullet.gameObject.SetActive(false);
        CreatedCount++;
        return bullet;
    }
}
