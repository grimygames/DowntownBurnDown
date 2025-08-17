using UnityEngine;
using UnityEngine.UI; // Required for the Slider class

public class SettingsManager : MonoBehaviour
{
    // A static float for the intensity multiplier, accessible from anywhere.
    // 1.0f means 100% intensity, 0.5f is 50%, etc.
    public static float cameraShakeIntensity = 1.0f;

    [Header("UI Elements")]
    [Tooltip("Drag your Camera Shake Intensity Slider UI element here.")]
    public Slider cameraShakeSlider;

    // Use a new key for PlayerPrefs since we are now storing a float, not an int.
    private const string CameraShakePrefKey = "CameraShakeIntensity";

    void Awake()
    {
        // Load the saved setting when the game starts.
        LoadSettings();

        if (cameraShakeSlider != null)
        {
            // Automatically link our method to the slider's OnValueChanged event.
            cameraShakeSlider.onValueChanged.AddListener(OnSliderValueChanged);
        }
        else
        {
            Debug.LogWarning("Camera Shake Slider is not assigned in the SettingsManager!");
        }
    }

    private void LoadSettings()
    {
        // Load the float value from PlayerPrefs. Default to 1 (full intensity) if not found.
        cameraShakeIntensity = PlayerPrefs.GetFloat(CameraShakePrefKey, 1.0f);

        // Update the UI slider's handle position to reflect the loaded setting.
        if (cameraShakeSlider != null)
        {
            cameraShakeSlider.value = cameraShakeIntensity;
        }
    }

    /// <summary>
    /// This method is called whenever the Slider's value changes.
    /// </summary>
    /// <param name="value">The new value from the slider (between 0 and 1).</param>
    public void OnSliderValueChanged(float value)
    {
        // Update the static variable so other scripts can use the new intensity.
        cameraShakeIntensity = value;
        
        // Save the new float value to the device's storage.
        PlayerPrefs.SetFloat(CameraShakePrefKey, cameraShakeIntensity);
        PlayerPrefs.Save();
    }
}