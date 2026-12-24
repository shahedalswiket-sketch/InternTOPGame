using UnityEngine;

/// <summary>
/// The one collider size shared by every character.
/// Player and all 5 minions: capsule 1 unit wide, 2 units tall, pivot at the feet.
/// The boss uses exactly double. Never edit the CapsuleCollider or the root scale by hand:
/// this component writes the standard values back. To make a character look bigger or
/// smaller, scale its "Model" child instead.
/// </summary>
[RequireComponent(typeof(CapsuleCollider), typeof(Rigidbody))]
public class StandardBody : MonoBehaviour
{
    public enum BodySize { Standard = 1, Boss = 2 }

    public const float Radius = 0.5f;
    public const float Height = 2f;

    [SerializeField] private BodySize size = BodySize.Standard;

    public float WorldRadius => Radius * (int)size;

    private void Reset() => Apply();
    private void OnValidate() => Apply();
    private void Awake() => Apply();

    public void SetSize(BodySize newSize)
    {
        size = newSize;
        Apply();
    }

    private void Apply()
    {
        float multiplier = (int)size;

        CapsuleCollider capsule = GetComponent<CapsuleCollider>();
        capsule.direction = 1;
        capsule.radius = Radius * multiplier;
        capsule.height = Height * multiplier;
        capsule.center = new Vector3(0f, Height * multiplier * 0.5f, 0f);
        capsule.isTrigger = false;

        Rigidbody body = GetComponent<Rigidbody>();
        body.useGravity = false;
        body.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionY;
        body.interpolation = RigidbodyInterpolation.Interpolate;

        transform.localScale = Vector3.one;
    }
}
