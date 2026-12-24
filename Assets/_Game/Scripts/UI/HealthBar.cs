using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>A bar that always shows current/max with no delay. Flashes and shakes when Hit() is called.</summary>
public class HealthBar : MonoBehaviour
{
    public Image fill;
    public TextMeshProUGUI label;
    public Color normalColor = new Color(0.35f, 0.85f, 0.35f);
    public Color hitColor = Color.white;

    private RectTransform rect;
    private Vector2 home;
    private Coroutine routine;

    private void Awake()
    {
        rect = (RectTransform)transform;
        home = rect.anchoredPosition;
        fill.color = normalColor;
    }

    public void Set(float current, float max)
    {
        // The fill stretches with its right anchor, so the rounded ends keep their shape.
        fill.rectTransform.anchorMax = new Vector2(max > 0f ? Mathf.Clamp01(current / max) : 0f, 1f);
        if (label != null) label.text = $"{Mathf.CeilToInt(current)}/{Mathf.CeilToInt(max)}";
    }

    public void Hit()
    {
        if (!isActiveAndEnabled) return;
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(HitRoutine());
    }

    private IEnumerator HitRoutine()
    {
        for (float t = 0f; t < 0.25f; t += Time.unscaledDeltaTime)
        {
            fill.color = Color.Lerp(hitColor, normalColor, t / 0.25f);
            rect.anchoredPosition = home + Random.insideUnitCircle * 8f;
            yield return null;
        }
        fill.color = normalColor;
        rect.anchoredPosition = home;
    }
}
