using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class RawImageFader : MonoBehaviour
{
    // Public variables to control the fade in, stay, and fade out durations
    public float fadeInDuration = 2.0f;  // Time in seconds for fade in
    public float stayDuration = 3.0f;    // Time in seconds to stay at full opacity
    public float fadeOutDuration = 2.0f; // Time in seconds for fade out
    public float startDelay = 1.0f;    // Time in seconds to wait before starting the fade

    private RawImage rawImage; // Reference to the RawImage component
    private float currentAlpha;  // Current alpha (opacity) value of the RawImage
    private Coroutine fadeCoroutine; // To store the coroutine, allowing us to stop it if needed

    // Start is called before the first frame update
    void Start()
    {
        // Get the RawImage component from the GameObject this script is attached to
        rawImage = GetComponent<RawImage>();
        // If the RawImage component is not found, log an error and disable the script
        if (rawImage == null)
        {
            Debug.LogError("RawImageFader: RawImage component not found on this GameObject!");
            this.enabled = false; // Disable the script to prevent further errors
            return;
        }

        // Set the initial alpha value to 0 (fully transparent)
        currentAlpha = 0f;
        rawImage.color = new Color(rawImage.color.r, rawImage.color.g, rawImage.color.b, currentAlpha);

        // Start the fade sequence when the script starts.
        // Removed StartFadeSequence() from here
        StartCoroutine(DelayedFade()); // Start the delayed fade coroutine
    }

    // Method to start the fade sequence
    public void StartFadeSequence()
    {
        // If a fade coroutine is already running, stop it first to prevent conflicts
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
        }
        // Start the FadeSequence coroutine
        fadeCoroutine = StartCoroutine(FadeSequence());
    }

    // New Coroutine to handle the delay before starting the fade sequence
    private IEnumerator DelayedFade()
    {
        yield return new WaitForSeconds(startDelay); // Wait for the specified delay
        StartFadeSequence(); // Start the fade sequence after the delay
    }

    // Coroutine to handle the fade in, stay, and fade out sequence
    private IEnumerator FadeSequence()
    {
        // --- Fade In ---
        float startTime = Time.time; // Record the start time for the fade in
        while (Time.time < startTime + fadeInDuration)
        {
            // Calculate the current alpha value based on the elapsed time
            currentAlpha = Mathf.Lerp(0f, 1f, (Time.time - startTime) / fadeInDuration);
            // Set the RawImage color with the updated alpha value
            rawImage.color = new Color(rawImage.color.r, rawImage.color.g, rawImage.color.b, currentAlpha);
            yield return null; // Wait for the next frame
        }
        // Ensure the alpha is exactly 1 at the end of the fade in
        currentAlpha = 1f;
        rawImage.color = new Color(rawImage.color.r, rawImage.color.g, rawImage.color.b, currentAlpha);

        // --- Stay ---
        yield return new WaitForSeconds(stayDuration); // Wait for the specified stay duration

        // --- Fade Out ---
        startTime = Time.time; // Record the start time for the fade out
        while (Time.time < startTime + fadeOutDuration)
        {
            // Calculate the current alpha value based on the elapsed time
            currentAlpha = Mathf.Lerp(1f, 0f, (Time.time - startTime) / fadeOutDuration);
            // Set the RawImage color with the updated alpha value
            rawImage.color = new Color(rawImage.color.r, rawImage.color.g, rawImage.color.b, currentAlpha);
            yield return null; // Wait for the next frame
        }
        // Ensure the alpha is exactly 0 at the end of the fade out
        currentAlpha = 0f;
        rawImage.color = new Color(rawImage.color.r, rawImage.color.g, rawImage.color.b, currentAlpha);

        fadeCoroutine = null; // Clear the coroutine reference
    }
}
