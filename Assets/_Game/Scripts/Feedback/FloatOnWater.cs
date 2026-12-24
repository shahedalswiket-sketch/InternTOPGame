using UnityEngine;

/// <summary>Scenery that bobs and rocks on the sea. Looks only, it has no collider.</summary>
public class FloatOnWater : MonoBehaviour
{
    public float bobHeight = 0.35f;
    public float bobSpeed = 0.9f;
    public float rockAngle = 6f;
    [Tooltip("Degrees per second around itself. 0 = always faces the same way.")]
    public float turnSpeed = 0f;

    private Vector3 startPosition;
    private Quaternion startRotation;
    private float offset;

    private void Start()
    {
        startPosition = transform.localPosition;
        startRotation = transform.localRotation;
        offset = Random.value * 10f; // so they never move together
    }

    private void Update()
    {
        float t = (Time.time + offset) * bobSpeed;
        transform.localPosition = startPosition + Vector3.up * Mathf.Sin(t) * bobHeight;
        transform.localRotation = Quaternion.Euler(0f, turnSpeed * Time.time, 0f) * startRotation
            * Quaternion.Euler(Mathf.Sin(t * 0.8f) * rockAngle, 0f, Mathf.Cos(t * 0.6f) * rockAngle);
    }
}
