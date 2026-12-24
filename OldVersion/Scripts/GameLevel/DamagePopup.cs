using UnityEngine;
using TMPro;

[RequireComponent(typeof(TextMeshPro))]
public class DamagePopup : MonoBehaviour
{
    public float riseSpeed = 1.5f;
    public float lifetime = 0.8f;
    public Color normalColor = Color.white;
    public Color critColor = Color.yellow;

    private float timer;
    private TextMeshPro label;
    private ObjectPool<DamagePopup> pool;
    private Color startColor;

    private void Awake()
    {
        label = GetComponent<TextMeshPro>();
    }

    public void Init(ObjectPool<DamagePopup> owningPool)
    {
        pool = owningPool;
    }

    public void Show(float amount, bool isCrit = false)
    {
        label.text = Mathf.RoundToInt(amount).ToString();
        startColor = isCrit ? critColor : normalColor;
        label.color = startColor;
        timer = 0f;
    }

    private void OnEnable()
    {
        timer = 0f;
    }

    private void Update()
    {
        transform.position += Vector3.up * riseSpeed * Time.deltaTime;

        timer += Time.deltaTime;
        float t = timer / lifetime;

        Color c = startColor;
        c.a = Mathf.Lerp(1f, 0f, t);
        label.color = c;

        if (timer >= lifetime)
        {
            if (pool != null) pool.Return(this);
            else gameObject.SetActive(false);
        }
    }
}