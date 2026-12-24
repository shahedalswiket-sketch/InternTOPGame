using UnityEngine;

/// <summary>A warning shape on the floor that fills up until the attack lands.</summary>
public class Telegraph : MonoBehaviour
{
    [Tooltip("Shows the whole danger area.")]
    public Transform area;
    [Tooltip("Grows until it covers the area.")]
    public Transform fill;
    public bool isLine;

    private float duration;
    private float elapsed;

    /// <summary>A lane starting at a point.</summary>
    public static Telegraph Line(Telegraph prefab, Vector3 from, Vector3 direction, float length, float width, float time)
    {
        Telegraph telegraph = Instantiate(prefab, OnFloor(from), Quaternion.LookRotation(direction));
        telegraph.transform.localScale = new Vector3(width, 1f, length);
        telegraph.duration = time;
        return telegraph;
    }

    public static Telegraph Circle(Telegraph prefab, Vector3 center, float radius, float time)
    {
        Telegraph telegraph = Instantiate(prefab, OnFloor(center), Quaternion.identity);
        telegraph.transform.localScale = new Vector3(radius * 2f, 1f, radius * 2f);
        telegraph.duration = time;
        return telegraph;
    }

    private static Vector3 OnFloor(Vector3 position) => new Vector3(position.x, 0.03f, position.z);

    private void Update()
    {
        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed / Mathf.Max(0.01f, duration));
        // Line prefabs have their pivot at the start, so scaling Z makes them grow forward.
        fill.localScale = isLine ? new Vector3(1f, 1f, t) : new Vector3(t, 1f, t);
        if (elapsed >= duration) Destroy(gameObject);
    }
}
