using UnityEngine;
using UnityEngine.UI; // Required for Button component
using System.Collections;

public class CanvasEnabler : MonoBehaviour
{
    // Assign your Canvas GameObject here in the Inspector
    public GameObject targetCanvas;

    public void EnableCanvas()
    {
        // Check if the targetCanvas is assigned to prevent NullReferenceException
        if (targetCanvas != null)
        {
            // Set the Canvas GameObject to active, making it visible
            targetCanvas.SetActive(true);
            Debug.Log("Canvas enabled: " + targetCanvas.name);
        }
        else
        {
            Debug.LogError("Target Canvas is not assigned in the Inspector for CanvasEnabler script on " + gameObject.name);
        }
    }

}
