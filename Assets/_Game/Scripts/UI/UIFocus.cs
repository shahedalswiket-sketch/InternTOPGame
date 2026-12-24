using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Selects a button so menus work with a gamepad straight away.</summary>
public static class UIFocus
{
    public static void Select(Selectable selectable)
    {
        if (EventSystem.current == null || selectable == null) return;
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(selectable.gameObject);
    }
}
