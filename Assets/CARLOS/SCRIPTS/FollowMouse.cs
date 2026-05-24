using UnityEngine;
using UnityEngine.InputSystem;

public class FollowMouseUI : MonoBehaviour
{
    [Tooltip("Drag your root Canvas here in the inspector")]
    public Canvas parentCanvas;

    private RectTransform rectTransform;

    void Start()
    {
        // Get the RectTransform of the UI Image this script is attached to
        rectTransform = GetComponent<RectTransform>();

        // Hide the default Windows/Mac cursor
        //Cursor.visible = false;
    }

    void Update()
    {
        if (Mouse.current != null)
        {
            // 1. Get the mouse position from the Input System
            Vector2 mousePos = Mouse.current.position.ReadValue();

            // 2. Convert the screen point to a point inside the Canvas
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                parentCanvas.transform as RectTransform,
                mousePos,
                parentCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : parentCanvas.worldCamera,
                out Vector2 localPoint);

            // 3. Apply the converted position
            rectTransform.anchoredPosition = localPoint;
        }
    }
}