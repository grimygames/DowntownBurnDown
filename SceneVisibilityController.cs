using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneVisibilityController : MonoBehaviour
{
    // The name of the scene where this GameObject should be active
    public string targetSceneName = "home"; // Make sure this matches your scene's name exactly

    void OnEnable()
    {
        // Subscribe to the scene loaded event
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        // Unsubscribe from the scene loaded event to prevent memory leaks
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void Start()
    {
        // Initial check when the script starts (e.g., if the scene is already loaded)
        SetVisibilityBasedOnCurrentScene();
		DontDestroyOnLoad(this);
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // This method is called whenever a new scene is loaded
        SetVisibilityBasedOnScene(scene.name);
    }

    void SetVisibilityBasedOnCurrentScene()
    {
        // Get the currently active scene
        Scene currentScene = SceneManager.GetActiveScene();
        SetVisibilityBasedOnScene(currentScene.name);
    }

    void SetVisibilityBasedOnScene(string loadedSceneName)
    {
        if (loadedSceneName == targetSceneName)
        {
            // If the loaded scene is the target scene, activate the GameObject
            gameObject.GetComponent<SpriteRenderer>().enabled = true;
            Debug.Log(gameObject.name + " activated for scene: " + loadedSceneName);
        }
        else
        {
            // If it's any other scene, deactivate the GameObject
            gameObject.GetComponent<SpriteRenderer>().enabled = false;
            Debug.Log(gameObject.name + " deactivated for scene: " + loadedSceneName);
        }
    }
}