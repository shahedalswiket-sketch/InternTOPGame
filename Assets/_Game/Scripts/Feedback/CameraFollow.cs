using UnityEngine;

/// <summary>Top-down camera: follows the player smoothly and shakes on hits.</summary>
[RequireComponent(typeof(Camera))]
public class CameraFollow : MonoBehaviour
{
    public static CameraFollow Instance { get; private set; }

    public Transform target;
    public Vector3 offset = new Vector3(0f, 16f, -8f);
    public float smoothTime = 0.12f;
    [Tooltip("Half of the floor area the camera shows. It stops at the arena edges.")]
    public Vector2 viewHalfSize = new Vector2(12f, 7f);

    private Vector2 limit;
    private Vector3 smoothPosition;
    private Vector3 velocity;
    private float shakeTime;
    private float shakeStrength;

    private void Awake()
    {
        Instance = this;
        transform.rotation = Quaternion.LookRotation(-offset);
    }

    public void EnterArena(Vector2 arenaSize)
    {
        limit = Vector2.Max(Vector2.zero, arenaSize * 0.5f + Vector2.one - viewHalfSize);
        smoothPosition = Goal();
        velocity = Vector3.zero;
        transform.position = smoothPosition;
    }

    public void Shake(float seconds, float strength)
    {
        if (shakeTime > 0f && strength < shakeStrength) return; // keep the stronger shake
        shakeTime = seconds;
        shakeStrength = strength;
    }

    private Vector3 Goal()
    {
        Vector3 p = target.position;
        return new Vector3(Mathf.Clamp(p.x, -limit.x, limit.x), 0f, Mathf.Clamp(p.z, -limit.y, limit.y)) + offset;
    }

    private void LateUpdate()
    {
        if (Time.deltaTime <= 0f) return;
        smoothPosition = Vector3.SmoothDamp(smoothPosition, Goal(), ref velocity, smoothTime);

        Vector3 shake = Vector3.zero;
        if (shakeTime > 0f)
        {
            shakeTime -= Time.unscaledDeltaTime;
            Vector2 random = Random.insideUnitCircle * shakeStrength;
            shake = new Vector3(random.x, 0f, random.y);
        }
        transform.position = smoothPosition + shake;
    }
}
