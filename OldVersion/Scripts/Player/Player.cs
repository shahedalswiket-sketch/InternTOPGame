using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Player : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;

    [Header("Optional - a child arrow/sphere that shows aim direction")]
    public Transform aimIndicator;

    [Header("Optional - drives idle/move animations via 'Speed' float param")]
    public Animator animator;

    private Rigidbody rb;
    private Vector2 lastAimDirection = Vector2.up;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezeRotationX
                        | RigidbodyConstraints.FreezeRotationZ
                        | RigidbodyConstraints.FreezePositionY;
    }

    public void Move(Vector2 direction)
    {
        Vector3 moveDir = new Vector3(direction.x, 0f, direction.y);


        Vector3 vel = rb.linearVelocity;
        vel.x = moveDir.x * moveSpeed;
        vel.z = moveDir.z * moveSpeed;
        rb.linearVelocity = vel;

        if (animator != null)
            animator.SetFloat("Speed", direction.magnitude);
    }

    public void Aim(Vector2 direction)
    {
        if (direction.sqrMagnitude < 0.01f)
            direction = lastAimDirection; 
        else
            lastAimDirection = direction.normalized;

        Vector3 aimDir3D = new Vector3(lastAimDirection.x, 0f, lastAimDirection.y);
        transform.forward = aimDir3D;

        if (aimIndicator != null)
            aimIndicator.forward = aimDir3D;
    }

    public Vector2 GetAimDirection() => lastAimDirection;
}