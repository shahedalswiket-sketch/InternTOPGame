using TMPro;
using UnityEngine;

/// <summary>A number that floats up and fades out.</summary>
[RequireComponent(typeof(TextMeshPro))]
public class DamagePopup : MonoBehaviour
{
    public float riseSpeed = 1.5f;
    public float lifetime = 0.7f;

    private TextMeshPro label;
    private DamagePopupSpawner owner;
    private Color color;
    private float age;

    private void Awake() => label = GetComponent<TextMeshPro>();

    public void Show(DamagePopupSpawner spawner, Vector3 position, float amount, Color textColor)
    {
        owner = spawner;
        transform.position = position;
        transform.rotation = Camera.main.transform.rotation;
        label.text = amount.ToString("0.#");
        color = textColor;
        label.color = color;
        age = 0f;
    }

    private void Update()
    {
        age += Time.deltaTime;
        transform.position += Vector3.up * riseSpeed * Time.deltaTime;
        color.a = 1f - age / lifetime;
        label.color = color;
        if (age >= lifetime) owner.Return(this);
    }
}
