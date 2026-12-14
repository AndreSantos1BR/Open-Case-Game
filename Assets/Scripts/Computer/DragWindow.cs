using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

// put this on the title bar of the window
public class DragWindow : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] RectTransform windowTransform;

    RectTransform parentRect;
    Canvas canvas;
    bool dragging;

    // distance between the window and the mouse when the click started
    Vector2 grabOffset;

    private void Awake()
    {
        // if not set, the window is the parent of the title bar
        if (windowTransform == null)
            windowTransform = transform.parent as RectTransform;

        parentRect = windowTransform.parent as RectTransform;
        canvas = GetComponentInParent<Canvas>().rootCanvas;
    }

    // detect mouse click
    public void OnPointerDown(PointerEventData eventData)
    {
        if (Mouse.current == null) return;

        if (GetMouseLocalPos(out Vector2 mousePos))
        {
            // keep the distance, so the window does not jump to the mouse
            grabOffset = windowTransform.anchoredPosition - mousePos;
            dragging = true;
            windowTransform.SetAsLastSibling(); // bring to front
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        dragging = false;
    }

    private void Update()
    {
        if (!dragging) return;

        // stop if the button was released outside of the title bar
        if (Mouse.current == null || !Mouse.current.leftButton.isPressed)
        {
            dragging = false;
            return;
        }

        // window follows the mouse keeping the original offset
        if (GetMouseLocalPos(out Vector2 mousePos))
            windowTransform.anchoredPosition = mousePos + grabOffset;
    }

    // mouse position in the window parent's local space
    bool GetMouseLocalPos(out Vector2 localPos)
    {
        // overlay canvas has no camera
        Camera cam = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;

        return RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentRect, Mouse.current.position.ReadValue(), cam, out localPos);
    }
}