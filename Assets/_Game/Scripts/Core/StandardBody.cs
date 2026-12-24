using UnityEngine;

// same collider for everyone, boss is x2. To resize a character scale its Model child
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
