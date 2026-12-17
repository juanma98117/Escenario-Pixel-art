using UnityEngine;
using UnityEngine.EventSystems;

public static class MenuUtils
{
    // Highlights a button so menus also work with the keyboard (arrows + Enter)
    public static void Select(GameObject button)
    {
        if (button == null || EventSystem.current == null) return;
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(button);
    }

    // Mouse users see only the hover highlight. The first arrow/W/S/Tab press
    // selects the first button so the menu can also be used with the keyboard.
    public static void SelectOnKeyboard(GameObject firstButton)
    {
        if (firstButton == null || EventSystem.current == null) return;
        GameObject current = EventSystem.current.currentSelectedGameObject;
        if (current != null && current.activeInHierarchy) return;
        if (Input.GetAxisRaw("Vertical") != 0f || Input.GetKeyDown(KeyCode.Tab))
            EventSystem.current.SetSelectedGameObject(firstButton);
    }

    public static void ClearSelection()
    {
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
    }
}
