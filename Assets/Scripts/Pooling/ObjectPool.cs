
using System.Collections.Generic;
using UnityEngine;
 
// Generic pool - works for Projectile now, and for any other Component (enemies, VFX...) later.
public class ObjectPool<T> where T : Component
{
    private readonly Stack<T> available = new Stack<T>();
    private readonly T prefab;
    private readonly Transform parent;

    public ObjectPool(T prefab, int prewarmCount = 0, Transform parent = null)
    {
        this.prefab = prefab;
        this.parent = parent;

        for (int i = 0; i < prewarmCount; i++)
        {
            T obj = Object.Instantiate(prefab, parent);
            obj.gameObject.SetActive(false);
            available.Push(obj);
        }
    }

    public T Get()
    {
        T obj = available.Count > 0 ? available.Pop() : Object.Instantiate(prefab, parent);
        obj.gameObject.SetActive(true);
        return obj;
    }

    public void Return(T obj)
    {
        obj.gameObject.SetActive(false);
        available.Push(obj);
    }
}
