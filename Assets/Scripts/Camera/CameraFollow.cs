using UnityEngine;


[RequireComponent(typeof(Camera))]
public class CameraFollow : MonoBehaviour
{
    public static CameraFollow Instance { get; private set; }

    public Transform target;
    public Vector3 offset = new Vector3(0f, 15f, 0f); 
    public float smoothTime = 0.15f;

    private Vector3 velocity;
    private Vector3 shakeOffset;
    private float shakeTimer;
    private float shakeMagnitude;

    private void Awake()
    {
        Instance = this;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;
        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref velocity, smoothTime);

        if (shakeTimer > 0f)
        {
            shakeTimer -= Time.deltaTime;
            shakeOffset = Random.insideUnitSphere * shakeMagnitude;
            shakeOffset.y = 0f; 
            transform.position += shakeOffset;
        }
    }

  
    public void Shake(float duration, float magnitude)
    {
        shakeTimer = duration;
        shakeMagnitude = magnitude;
    }
}