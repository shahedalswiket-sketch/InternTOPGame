using UnityEngine;

public class DamagePopupSpawner : MonoBehaviour
{
    public static DamagePopupSpawner Instance { get; private set; }

    public DamagePopup popupPrefab;
    public int poolPrewarm = 20;
    public Vector3 spawnOffset = new Vector3(0f, 1.5f, 0f);

    private ObjectPool<DamagePopup> pool;

    private void Awake()
    {
        Instance = this;
        if (popupPrefab != null)
            pool = new ObjectPool<DamagePopup>(popupPrefab, poolPrewarm, transform);
    }

    public void Spawn(Vector3 worldPosition, float amount, bool isCrit = false)
    {
        if (pool == null) return;

        DamagePopup popup = pool.Get();
        popup.Init(pool);
        popup.transform.position = worldPosition + spawnOffset;
        popup.transform.rotation = Quaternion.identity;
        popup.Show(amount, isCrit);
    }
}