using UnityEngine;

/// <summary>Spikes that rise and fall on a timer. The plate turns red shortly before they rise.</summary>
[RequireComponent(typeof(BoxCollider))]
public class FloorTrap : Trap
{
    [Header("Timing in seconds")]
    public float hiddenTime = 1.6f;
    public float warningTime = 0.6f;
    public float raisedTime = 0.8f;
    [Tooltip("Shifts this trap's cycle so neighbours are not in sync.")]
    public float startOffset;

    [Header("Parts")]
    public Transform spikes;
    public Renderer plate;
    public Color safeColor = new Color(0.45f, 0.45f, 0.5f);
    public Color warningColor = new Color(1f, 0.25f, 0.15f);
    public float hiddenHeight = -0.8f;

    public bool IsRaised { get; private set; }

    private float clock;
    private MaterialPropertyBlock block;

    private void Start()
    {
        if (!Application.isPlaying) return;
        block = new MaterialPropertyBlock();
        clock = startOffset;
    }

    private void FixedUpdate()
    {
        clock += Time.fixedDeltaTime;
        float t = Mathf.Repeat(clock, hiddenTime + warningTime + raisedTime);
        bool warning = t >= hiddenTime && t < hiddenTime + warningTime;
        bool raised = t >= hiddenTime + warningTime;

        if (raised && !IsRaised) Feedback.Trap(triggerEffect, transform.position);
        IsRaised = raised;

        float height = Mathf.MoveTowards(spikes.localPosition.y, raised ? 0f : hiddenHeight, 12f * Time.fixedDeltaTime);
        spikes.localPosition = new Vector3(spikes.localPosition.x, height, spikes.localPosition.z);

        block.SetColor("_BaseColor", warning || raised ? warningColor : safeColor);
        plate.SetPropertyBlock(block);
    }

    private void OnTriggerStay(Collider other)
    {
        if (IsRaised) Hurt(other);
    }
}
