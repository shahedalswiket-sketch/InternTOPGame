using UnityEngine;

// for models with no skeleton (ducks and the prototype)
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
    [Tooltip("Rocks left and right with every hop, like a duck walking.")]
    public float waddleAngle;
    [Tooltip("Small breathing movement while standing still.")]
    public float idleSquash;
    [Tooltip("Tilts forward when attacking.")]
    public float peckAngle;

    [Header("Sounds (optional)")]
    public AudioClip[] hopSounds;
    public AudioClip[] attackSounds;
    public AudioClip[] deathSounds;
    public AudioClip windupSound;
    public AudioClip dashSound;
    [Range(0f, 1f)] public float volume = 0.4f;

    private Vector3 baseScale;
    private Vector3 basePosition;
    private Vector3 middle;
    private Vector3 movement;
    private float hopClock;
    private float roll;
    private float punch;
    private float peck;
    private float deathClock = -1f;
    private bool windup;
    private bool dashing;

    protected override Transform VisualRoot => model;

    protected override void Awake()
    {
        base.Awake();
        baseScale = model.localScale;
        basePosition = model.localPosition;
        Renderer body = model.GetComponentInChildren<Renderer>();
        if (body != null) middle = Vector3.up * (body.bounds.center.y - model.position.y);
        hopClock = Random.value;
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
        float waddle = 0f;

        if (flies)
        {
            hopClock += Time.deltaTime;
            height = 0.35f + Mathf.Sin(hopClock * 3f) * 0.12f;
            stretch = Mathf.Sin(hopClock * 3f) * idleSquash;
        }
        else
        {
            // finish the hop before stopping
            bool inTheAir = Mathf.Repeat(hopClock, 1f) > 0.05f;
            float before = hopClock;
            if (speed > 0.1f || inTheAir) hopClock += hopsPerSecond * Time.deltaTime;
            if (speed > 0.1f && Mathf.Floor(hopClock) > Mathf.Floor(before)) PlaySound(hopSounds, 0.5f);
            float arc = speed > 0.1f || inTheAir ? Mathf.Sin(Mathf.Repeat(hopClock, 1f) * Mathf.PI) : 0f;
            height = arc * hopHeight;
            stretch = speed > 0.1f ? (arc - 0.5f) * 0.2f : Mathf.Sin(Time.time * 4f) * idleSquash;
            waddle = Mathf.Sin(hopClock * Mathf.PI) * waddleAngle * speed;
        }

        punch = Mathf.MoveTowards(punch, 0f, 6f * Time.deltaTime);
        peck = Mathf.MoveTowards(peck, 0f, 5f * Time.deltaTime);
        stretch -= punch * 0.25f;
        if (windup) stretch = -0.25f + Mathf.Sin(Time.time * 50f) * 0.05f;

        roll = dashing && rollsOnDash ? roll + 1080f * Time.deltaTime : 0f;
        Quaternion spin = Quaternion.Euler(roll, 0f, 0f);
        model.localPosition = basePosition + Vector3.up * height + middle - spin * middle;
        model.localRotation = Quaternion.Euler(movement.z * leanAngle + peck * peckAngle, 0f, waddle - movement.x * leanAngle) * spin;
        model.localScale = Vector3.Scale(baseScale, new Vector3(1f - stretch * 0.5f, 1f + stretch, 1f - stretch * 0.5f));
    }

    private void AnimateDeath()
    {
        deathClock += Time.deltaTime;
        float size = (1f - Mathf.Clamp01((deathClock - 0.3f) / 0.4f));
        Quaternion tip = Quaternion.Euler(0f, 0f, Mathf.Clamp01(deathClock / 0.2f) * 90f);
        model.localRotation = tip;
        model.localScale = baseScale * size;
        model.localPosition = basePosition + (middle - tip * middle) * size;
    }

    public override void SetMovement(Vector3 worldMovement)
    {
        movement = transform.InverseTransformDirection(Vector3.ClampMagnitude(worldMovement, 1f));
    }

    public override void PlayAttack()
    {
        punch = 1f;
        peck = 1f;
        PlaySound(attackSounds, 1f);
    }

    public override void PlayHit() => punch = 1f;

    public override void SetWindup(bool value)
    {
        windup = value;
        if (value) PlaySound(windupSound, 1f);
    }

    public override void SetDashing(bool value)
    {
        dashing = value;
        if (value) PlaySound(dashSound, 1f);
    }

    public override void PlayDeath()
    {
        if (deathClock >= 0f) return;
        deathClock = 0f;
        StopFlash();
        PlaySound(deathSounds, 1f);
    }

    private void PlaySound(AudioClip[] clips, float scale)
    {
        if (clips != null && clips.Length > 0) PlaySound(clips[Random.Range(0, clips.Length)], scale);
    }

    private void PlaySound(AudioClip clip, float scale)
    {
        if (clip != null && AudioManager.Instance != null) AudioManager.Instance.PlayClip(clip, volume * scale);
    }
}
