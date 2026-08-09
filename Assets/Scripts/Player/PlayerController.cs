using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Player))]
public class PlayerController : MonoBehaviour
{
    [Header("Fire mode - toggle to test feel (Open Question #1 in the GDD)")]
    public bool autoFire = false; // false = hold-to-fire, true = fires automatically while aiming

    private Player player;
    private Weapon weapon;
    private Camera cachedCamera;

    private void Awake()
    {
        player = GetComponent<Player>();
        weapon = GetComponent<Weapon>();
    }

    private void Start()
    {
        cachedCamera = Camera.main;
        if (cachedCamera == null)
            Debug.LogWarning("PlayerController: no camera tagged 'MainCamera' found - mouse aim won't work until one exists.");
    }

    private void Update()
    {
        HandleInput();
    }

    public void HandleInput()
    {
        Vector2 moveInput = ReadMoveInput();
        Vector2 aimInput = ReadAimInput();

        player.Move(moveInput);

        bool isAiming = aimInput.sqrMagnitude > 0.01f;
        if (isAiming)
            player.Aim(aimInput);

        if (weapon == null) return;

        bool fireHeld = ReadFireInput();

        if (autoFire && isAiming)
            weapon.TryFire(player.GetAimDirection());
        else if (!autoFire && fireHeld)
            weapon.TryFire(player.GetAimDirection());
    }

    private Vector2 ReadMoveInput()
    {
        Vector2 input = Vector2.zero;

        if (Gamepad.current != null)
            input = Gamepad.current.leftStick.ReadValue();

        // Keyboard fallback (WASD) so you can test without a controller plugged in
        if (input == Vector2.zero && Keyboard.current != null)
        {
            float x = (Keyboard.current.dKey.isPressed ? 1 : 0) - (Keyboard.current.aKey.isPressed ? 1 : 0);
            float y = (Keyboard.current.wKey.isPressed ? 1 : 0) - (Keyboard.current.sKey.isPressed ? 1 : 0);
            input = new Vector2(x, y);
        }

        return input;
    }

    private Vector2 ReadAimInput()
    {
        Vector2 input = Vector2.zero;

        if (Gamepad.current != null)
            input = Gamepad.current.rightStick.ReadValue();

        // Mouse fallback: aim toward the mouse position on the ground plane
        if (input == Vector2.zero && Mouse.current != null && cachedCamera != null)
        {
            Ray ray = cachedCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
            Plane ground = new Plane(Vector3.up, transform.position);
            if (ground.Raycast(ray, out float distance) && distance > 0.01f)
            {
                Vector3 hitPoint = ray.GetPoint(distance);
                Vector3 dir = hitPoint - transform.position;
                if (dir.sqrMagnitude > 0.01f)
                    input = new Vector2(dir.x, dir.z).normalized;
            }
        }

        return input;
    }

    private bool ReadFireInput()
    {
        if (Gamepad.current != null)
            return Gamepad.current.rightTrigger.isPressed || Gamepad.current.rightShoulder.isPressed;

        if (Mouse.current != null)
            return Mouse.current.leftButton.isPressed;

        return false;
    }
}
