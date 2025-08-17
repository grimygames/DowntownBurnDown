using UnityEngine;

/// <summary>
/// Controls the alternating on/off state of two GameObjects to simulate
/// rotating cop car lights in a top-down 2D game.
/// </summary>
public class CopCarLights : MonoBehaviour
{
    [Tooltip("The GameObject representing the first light (e.g., red light).")]
    public GameObject redLightGameObject;

    [Tooltip("The GameObject representing the second light (e.g., blue light).")]
    public GameObject blueLightGameObject;

    [Tooltip("The time in seconds between each light toggle.")]
    [Range(0.05f, 1.0f)] // Restrict the range for sensible values
    public float lightToggleInterval = 0.15f;

    private float _timer;
    private bool _isRedLightActive = true; // Tracks which light is currently "on"

    /// <summary>
    /// Called when the script instance is being loaded.
    /// Initializes the light states.
    /// </summary>
    void Start()
    {
        // Ensure both light GameObjects are assigned.
        if (redLightGameObject == null)
        {
            Debug.LogError("Red Light GameObject is not assigned in CopCarLights script on " + gameObject.name);
            enabled = false; // Disable script if essential references are missing
            return;
        }
        if (blueLightGameObject == null)
        {
            Debug.LogError("Blue Light GameObject is not assigned in CopCarLights script on " + gameObject.name);
            enabled = false; // Disable script if essential references are missing
            return;
        }

        // Set initial state: Red light on, Blue light off.
        redLightGameObject.SetActive(true);
        blueLightGameObject.SetActive(false);
        _isRedLightActive = true;
        _timer = lightToggleInterval; // Initialize timer to immediately toggle on first update
    }

    /// <summary>
    /// Called once per frame. Handles the light toggling logic.
    /// </summary>
    void Update()
    {
        // Decrement the timer by the time elapsed since last frame.
        _timer -= Time.deltaTime;

        // If the timer has run out, toggle the lights.
        if (_timer <= 0f)
        {
            ToggleLights();
            // Reset the timer for the next toggle.
            _timer = lightToggleInterval;
        }
    }

    /// <summary>
    /// Toggles the active state of the red and blue light GameObjects.
    /// </summary>
    private void ToggleLights()
    {
        if (_isRedLightActive)
        {
            // If red was active, turn it off and turn blue on.
            redLightGameObject.SetActive(false);
            blueLightGameObject.SetActive(true);
        }
        else
        {
            // If blue was active, turn it off and turn red on.
            redLightGameObject.SetActive(true);
            blueLightGameObject.SetActive(false);
        }
        // Invert the state for the next toggle.
        _isRedLightActive = !_isRedLightActive;
    }
}
