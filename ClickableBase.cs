using UnityEngine;
using UnityEngine.UI;

public class ClickableBase : MonoBehaviour
{
    public GameObject canvas;
    public Text promptText;
    public Camera mainCamera;

    void Start()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
            if (mainCamera == null)
            {
                Debug.LogError("Main Camera not found. Please assign it in the Inspector.");
                enabled = false;
                return;
            }
        }
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition); // Crucial for 2D
            RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero); // Raycast from mouse, direction is zero since we just want what is at the mouse position

            if (hit.collider != null)
            {
                //Debug.Log("Raycast 2D hit: " + hit.collider.gameObject.name); // Uncomment for debugging

                if (hit.collider.gameObject == gameObject)
                {
                    Debug.Log("ClickableBase script on " + gameObject.name + " was hit!");

                    Time.timeScale = 0;
                    canvas.SetActive(true);
                    promptText.text = "Would you like to continue to the next scene?";
                }
            }
        }
    }
}