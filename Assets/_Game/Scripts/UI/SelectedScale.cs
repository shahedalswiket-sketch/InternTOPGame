using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Enlarges the button that is selected, so gamepad players see where they are.</summary>
public class SelectedScale : MonoBehaviour, ISelectHandler, IDeselectHandler, IPointerEnterHandler
{
    public float selectedScale = 1.08f;

    private void OnEnable() => transform.localScale = Vector3.one;
    public void OnSelect(BaseEventData data) => transform.localScale = Vector3.one * selectedScale;
    public void OnDeselect(BaseEventData data) => transform.localScale = Vector3.one;
    public void OnPointerEnter(PointerEventData data) => EventSystem.current.SetSelectedGameObject(gameObject);
}
