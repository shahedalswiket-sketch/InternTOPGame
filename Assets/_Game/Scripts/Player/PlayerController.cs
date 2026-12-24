using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Reads input. Gamepad: left stick moves, right stick aims, trigger fires.
/// Keyboard and mouse work too: WASD, mouse aim, left button fires.
/// </summary>
[RequireComponent(typeof(Player))]
public class PlayerController : MonoBehaviour
{
    [Tooltip("On: pushing the right stick also fires. Off: only the trigger fires. (GDD section 11)")]
    public bool fireOnStickAim = true;
    [Range(0.1f, 0.9f)] public float stickDeadZone = 0.25f;

    private Player player;
    private Camera mainCamera;
    private bool usingMouse;

    private void Awake() => player = GetComponent<Player>();
    private void Start() => mainCamera = Camera.main;

    private void Update()
    {
        if (GameClock.IsPaused) return;

        if (player.Health.IsDead)
        {
            player.Move(Vector2.zero);
            return;
        }

        Gamepad pad = Gamepad.current;
        Vector2 stickMove = pad != null ? pad.leftStick.ReadValue() : Vector2.zero;
        Vector2 stickAim = pad != null ? pad.rightStick.ReadValue() : Vector2.zero;
        bool trigger = pad != null && (pad.rightTrigger.isPressed || pad.rightShoulder.isPressed);
        bool stickAiming = stickAim.magnitude > stickDeadZone;
        bool stickMoving = stickMove.magnitude > stickDeadZone;

        UpdateActiveDevice(stickAiming || stickMoving || trigger);

        Vector2 move = stickMoving ? stickMove : ReadKeyboardMove();
        player.Move(move);

        if (stickAiming) player.Aim(stickAim);
        else if (usingMouse) player.Aim(ReadMouseAim());
        else if (stickMoving) player.Aim(stickMove);

        bool mouseFire = usingMouse && Mouse.current != null && Mouse.current.leftButton.isPressed;
        if (trigger || mouseFire || (fireOnStickAim && stickAiming))
            player.Weapon.TryFire(player.AimDirection);
    }

    private void UpdateActiveDevice(bool padUsed)
    {
        if (padUsed)
            usingMouse = false;
        else if (Mouse.current != null &&
                 (Mouse.current.delta.ReadValue().sqrMagnitude > 1f || Mouse.current.leftButton.isPressed))
            usingMouse = true;
    }

    private static Vector2 ReadKeyboardMove()
    {
        Keyboard keys = Keyboard.current;
        if (keys == null) return Vector2.zero;
        float x = (keys.dKey.isPressed ? 1 : 0) - (keys.aKey.isPressed ? 1 : 0);
        float y = (keys.wKey.isPressed ? 1 : 0) - (keys.sKey.isPressed ? 1 : 0);
        return new Vector2(x, y);
    }

    private Vector2 ReadMouseAim()
    {
        if (mainCamera == null) return Vector2.zero;
        Ray ray = mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
        // Aim on the plane the bullets fly on, so shots go where the cursor points.
        Plane plane = new Plane(Vector3.up, player.Weapon.muzzle.position);
        if (!plane.Raycast(ray, out float distance)) return Vector2.zero;
        Vector3 direction = ray.GetPoint(distance) - transform.position;
        return new Vector2(direction.x, direction.z);
    }
}
