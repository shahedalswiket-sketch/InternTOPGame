using UnityEngine;

[RequireComponent(typeof(StandardBody), typeof(PlayerHealth), typeof(Weapon))]
public class Player : MonoBehaviour
{
    public PlayerStats stats;
    public CharacterVisual visual;
    public float turnSpeed = 1080f;

    public float MoveSpeed { get; private set; }
    public Vector3 AimDirection { get; private set; } = Vector3.forward;
    public Weapon Weapon { get; private set; }
    public PlayerHealth Health { get; private set; }

    private Rigidbody body;
    private Vector3 moveInput;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        Weapon = GetComponent<Weapon>();
        Health = GetComponent<PlayerHealth>();
        MoveSpeed = stats.moveSpeed;
        Weapon.Setup(stats);
        Health.Setup(stats);
        // uncomment to see in the Console: shows the player numbers at the start
        // Debug.Log("Player ready  HP: " + Health.MaxHP + "  speed: " + MoveSpeed);
    }

    public void Move(Vector2 input)
    {
        input = Vector2.ClampMagnitude(input, 1f);
        moveInput = new Vector3(input.x, 0f, input.y);
    }

    public void Aim(Vector2 input)
    {
        if (input.sqrMagnitude > 0.01f)
            AimDirection = new Vector3(input.x, 0f, input.y).normalized;
    }

    public void AddMoveSpeed(float amount) => MoveSpeed += amount;

    public void Teleport(Vector3 position)
    {
        position.y = 0f;
        body.linearVelocity = Vector3.zero;
        body.position = position;
        transform.position = position;
    }

    private void FixedUpdate()
    {
        if (Health.IsDead) moveInput = Vector3.zero;
        body.linearVelocity = moveInput * MoveSpeed;
    }

    private void Update()
    {
        if (Health.IsDead) return;
        Quaternion look = Quaternion.LookRotation(AimDirection);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, look, turnSpeed * Time.deltaTime);
        visual.SetMovement(moveInput);
    }
}
