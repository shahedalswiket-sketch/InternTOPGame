using System.Collections.Generic;
using UnityEngine;

/// <summary>Pool of floating damage numbers.</summary>
public class DamagePopupSpawner : MonoBehaviour
{
    public static DamagePopupSpawner Instance { get; private set; }

    public DamagePopup popupPrefab;
    public Vector3 offset = new Vector3(0f, 2.3f, 0f);

    private readonly Stack<DamagePopup> free = new Stack<DamagePopup>();

    private void Awake() => Instance = this;

    public void Spawn(Vector3 position, float amount, Color color)
    {
        DamagePopup popup = free.Count > 0 ? free.Pop() : Instantiate(popupPrefab, transform);
        popup.gameObject.SetActive(true);
        Vector3 jitter = new Vector3(Random.Range(-0.3f, 0.3f), 0f, 0f);
        popup.Show(this, position + offset + jitter, amount, color);
    }

    public void Return(DamagePopup popup)
    {
        popup.gameObject.SetActive(false);
        free.Push(popup);
    }
}
