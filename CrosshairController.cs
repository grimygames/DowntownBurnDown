using UnityEngine;
using UnityEngine.UI;

public class CrosshairController : MonoBehaviour
{
    private RectTransform crosshairRectTransform;
    private CanvasRenderer canvasRenderer;

    void Start()
    {
        // Get the required components
        crosshairRectTransform = GetComponent<RectTransform>();
        canvasRenderer = GetComponent<CanvasRenderer>();

        // Hide the hardware cursor
        Cursor.visible = true;
    }

    void LateUpdate()
    {
        // Ensure the crosshair's position is updated after all other game logic
        Vector2 mousePosition = Input.mousePosition;
        crosshairRectTransform.position = mousePosition;

    }
}