using UnityEngine;

/// <summary>
/// Everything visual about a character: animations and colour flashes.
/// To change how a character looks, replace the object under "Model" and assign its Animator here.
/// </summary>
public class CharacterVisual : MonoBehaviour
{
    public Animator animator;

    private static readonly int MoveX = Animator.StringToHash("MoveX");
    private static readonly int MoveY = Animator.StringToHash("MoveY");
    private static readonly int AttackTrigger = Animator.StringToHash("Attack");
    private static readonly int HitTrigger = Animator.StringToHash("Hit");
    private static readonly int Windup = Animator.StringToHash("Windup");
    private static readonly int Dash = Animator.StringToHash("Dash");
    private static readonly int Dead = Animator.StringToHash("Dead");
    private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

    protected virtual Transform VisualRoot => animator.transform;

    private Renderer[] renderers;
    private MaterialPropertyBlock block;
    private float flashTimer;
    private bool isPlayingDeath;

    protected virtual void Awake()
    {
        renderers = VisualRoot.GetComponentsInChildren<Renderer>();
        block = new MaterialPropertyBlock();
        if (animator != null) animator.applyRootMotion = false;
    }

    protected virtual void Update()
    {
        if (flashTimer <= 0f) return;
        flashTimer -= Time.deltaTime;
        if (flashTimer <= 0f) SetTint(Color.white);
    }

    /// <summary>World-space movement, length 0 to 1. Picks run forward, back, left or right.</summary>
    public virtual void SetMovement(Vector3 worldMovement)
    {
        Vector3 local = transform.InverseTransformDirection(Vector3.ClampMagnitude(worldMovement, 1f));
        animator.SetFloat(MoveX, local.x, 0.08f, Time.deltaTime);
        animator.SetFloat(MoveY, local.z, 0.08f, Time.deltaTime);
    }

    public virtual void PlayAttack() => animator.SetTrigger(AttackTrigger);
    public virtual void PlayHit() => animator.SetTrigger(HitTrigger);
    public virtual void SetWindup(bool value) => animator.SetBool(Windup, value);
    public virtual void SetDashing(bool value) => animator.SetBool(Dash, value);

    public void FlashHit()
    {
        SetTint(new Color(1f, 0.3f, 0.3f));
        flashTimer = 0.1f;
        PlayHit();
    }

    protected void StopFlash()
    {
        flashTimer = 0f;
        SetTint(Color.white);
    }

    public virtual void PlayDeath()
    {
        if (isPlayingDeath) return;
        isPlayingDeath = true;
        StopFlash();
        animator.SetBool(Dead, true);
    }

    public void SetTint(Color color)
    {
        block.SetColor(BaseColor, color);
        foreach (Renderer r in renderers) r.SetPropertyBlock(color == Color.white ? null : block);
    }
}
