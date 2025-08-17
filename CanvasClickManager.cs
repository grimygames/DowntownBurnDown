using UnityEngine;
using UnityEngine.SceneManagement;

public class CanvasClickManager : MonoBehaviour
{
    // The name of the scene to load when the mouse is clicked.
    public string sceneToLoad;

    // Update is called once per frame.
    void Update()
    {
        // Check for a left mouse button click.
        if (Input.GetMouseButtonDown(0))
        {
            // Check if a scene name has been provided in the Inspector.
            if (!string.IsNullOrEmpty(sceneToLoad))
            {
                SceneManager.LoadScene(sceneToLoad);
            }
            else
            {
                Debug.LogError("No scene name provided for scene transition!");
            }
        }
    }
}