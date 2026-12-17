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
}
