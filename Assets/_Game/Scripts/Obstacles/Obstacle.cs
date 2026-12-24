using UnityEngine;

// snaps to the grid in the editor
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
