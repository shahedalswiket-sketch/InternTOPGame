using UnityEngine;

/// <summary>
/// Visual for models without a skeleton (ducks, prototype shapes): hopping, squash and stretch.
/// To change how a character looks, replace the object under "Model".
/// </summary>
public class HopVisual : CharacterVisual
{
    [Tooltip("The \"Model\" child. Only this object is animated, never the collider.")]
    public Transform model;

    [Header("Hop")]
    public float hopHeight = 0.35f;
    public float hopsPerSecond = 3f;
    public float leanAngle = 12f;
    [Tooltip("Flying characters bob gently instead of hopping.")]
    public bool flies;
    [Tooltip("Rolls forward while dashing.")]
    public bool rollsOnDash;

    private Vector3 baseScale;
    private Vector3 basePosition;
    private Vector3 movement;
    private float hopClock;
    private float roll;
    private float punch;
    private float deathClock = -1f;
    private bool windup;
    private bool dashing;

    protected override Transform VisualRoot => model;

    protected override void Awake()
    {
        base.Awake();
        baseScale = model.localScale;
        basePosition = model.localPosition;
        hopClock = Random.value; // so a group never hops in step
    }

    protected override void Update()
    {
        base.Update();
        if (deathClock >= 0f) AnimateDeath();
        else AnimateAlive();
    }

    private void AnimateAlive()
    {
        float speed = Mathf.Clamp01(movement.magnitude);
        float height;
        float stretch;

        if (flies)
        {
            hopClock += Time.deltaTime;
            height = 0.35f + Mathf.Sin(hopClock * 3f) * 0.12f;
            stretch = 0f;
        }
        else
        {
            // Always finish the hop, so nobody freezes in the air.
            bool inTheAir = Mathf.Repeat(hopClock, 1f) > 0.05f;
            if (speed > 0.1f || inTheAir) hopClock += hopsPerSecond * Time.deltaTime;
            float arc = speed > 0.1f || inTheAir ? Mathf.Sin(Mathf.Repeat(hopClock, 1f) * Mathf.PI) : 0f;
            height = arc * hopHeight;
            stretch = speed > 0.1f ? (arc - 0.5f) * 0.2f : 0f;
        }

        punch = Mathf.MoveTowards(punch, 0f, 6f * Time.deltaTime);
        stretch -= punch * 0.25f;
        if (windup) stretch = -0.25f + Mathf.Sin(Time.time * 50f) * 0.05f;

        roll = dashing && rollsOnDash ? roll + 1080f * Time.deltaTime : 0f;
        model.localPosition = basePosition + Vector3.up * height;
        model.localRotation = Quaternion.Euler(movement.z * leanAngle + roll, 0f, -movement.x * leanAngle);
        model.localScale = Vector3.Scale(baseScale, new Vector3(1f - stretch * 0.5f, 1f + stretch, 1f - stretch * 0.5f));
    }

    // Tips over on its side, then shrinks away.
    private void AnimateDeath()
    {
        deathClock += Time.deltaTime;
        model.localRotation = Quaternion.Euler(0f, 0f, Mathf.Clamp01(deathClock / 0.2f) * 90f);
        model.localScale = baseScale * (1f - Mathf.Clamp01((deathClock - 0.3f) / 0.4f));
    }

    /// <summary>World-space movement, length 0 to 1. Makes the character hop and lean that way.</summary>
    public override void SetMovement(Vector3 worldMovement)
    {
        movement = transform.InverseTransformDirection(Vector3.ClampMagnitude(worldMovement, 1f));
    }

    public override void PlayAttack() => punch = 1f;
    public override void PlayHit() => punch = 1f;
    public override void SetWindup(bool value) => windup = value;
    public override void SetDashing(bool value) => dashing = value;

    public override void PlayDeath()
    {
        if (deathClock >= 0f) return;
        deathClock = 0f;
        StopFlash();
    }
}
