using UnityEngine;

/// <summary>Anything placed in an arena layout. Keeps itself snapped to the 1-unit grid while editing.</summary>
[ExecuteAlways]
public abstract class Obstacle : MonoBehaviour
{
#if UNITY_EDITOR
    private void Update()
    {
        if (Application.isPlaying) return;
        Vector3 p = transform.localPosition;
        Vector3 snapped = new Vector3(Mathf.Round(p.x * 2f) / 2f, 0f, Mathf.Round(p.z * 2f) / 2f);
        if (p != snapped) transform.localPosition = snapped;
        if (transform.localScale != Vector3.one) transform.localScale = Vector3.one;
    }
#endif
}
