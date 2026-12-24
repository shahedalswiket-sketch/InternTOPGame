using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class UIFocus
{
    public static void Select(Selectable selectable)
    {
        if (EventSystem.current == null || selectable == null) return;
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(selectable.gameObject);
    }
}
