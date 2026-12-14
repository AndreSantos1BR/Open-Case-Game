using UnityEngine;
using UnityEngine.InputSystem;

public class FakeCursor : MonoBehaviour
{
    // area that the cursor is confined to
    [SerializeField] RectTransform area;
    [SerializeField] Vector2 offset = new Vector2(-1, 0);

    RectTransform rect;
    Canvas canvas;

    private void Awake()
    {
        rect = (RectTransform)transform;
        canvas = GetComponentInParent<Canvas>().rootCanvas;
    }

    private void Update()
    {
        if (Mouse.current == null || area == null)
            return;

        // follow the actual mouse
        Vector2 screenPos = Mouse.current.position.ReadValue();

        // overlay canvas has no camera
        Camera cam = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;

        // mouse position in the area's local space
        RectTransformUtility.ScreenPointToLocalPointInRectangle(area, screenPos, cam, out Vector2 localPos);

        // clamp inside the area
        Rect r = area.rect;
        localPos.x = Mathf.Clamp(localPos.x, r.xMin, r.xMax);
        localPos.y = Mathf.Clamp(localPos.y, r.yMin, r.yMax);

        // apply the offset (in the area's local space)
        localPos += offset;

        // back to world space and move the cursor
        rect.position = area.TransformPoint(localPos);
    }
}