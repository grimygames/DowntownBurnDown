using UnityEngine;
using UnityEngine.UI; // Required for Button
using System.IO;    // Required for Directory and File operations
using System.Collections; // Required for Coroutines
using TMPro; // Required for TMP_Text

public class DeleteSAVE : MonoBehaviour
{
    public Button clearDataButton;
    public TMP_Text statusMessageText; // Changed to TMP_Text for TextMeshPro
    public float fadeDuration = 0.5f; // Duration for the fade-in and fade-out effect for text and canvas
    public float displayDuration = 1.0f; // How long the text stays fully visible between fades
    public GameObject canvasToClose; // Reference to the canvas GameObject to close
    public float closeCanvasDelay = 2.0f; // Delay in seconds before starting the canvas fade-out

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Check if the clearDataButton is assigned in the Inspector
        if (clearDataButton == null)
        {
            Debug.LogError("Clear Data Button is not assigned! Please assign it in the Inspector.");
            // Optionally disable the script or button if critical references are missing
            // this.enabled = false;
            return;
        }

        // Check if the statusMessageText (TMP_Text) is assigned in the Inspector
        if (statusMessageText == null)
        {
            Debug.LogError("Status Message Text (TMP) is not assigned! Please assign it in the Inspector.");
            // this.enabled = false;
            return;
        }

        // Check if the canvasToClose GameObject is assigned
        if (canvasToClose == null)
        {
            Debug.LogWarning("Canvas To Close is not assigned! Please assign it in the Inspector if you want a canvas to be closed.");
        }
        else
        {
            // Ensure the canvas to close has a CanvasGroup component for fading
            if (canvasToClose.GetComponent<CanvasGroup>() == null)
            {
                Debug.LogWarning($"Canvas '{canvasToClose.name}' does not have a CanvasGroup component. Adding one for fading functionality.");
                canvasToClose.AddComponent<CanvasGroup>();
            }
        }

        // Ensure the status message text is initially transparent
        // This prevents it from being visible immediately when the scene loads
        Color originalColor = statusMessageText.color;
        statusMessageText.color = new Color(originalColor.r, originalColor.g, originalColor.b, 0);
    }

    // This method is called when the clearDataButton is clicked (assuming it's hooked up in the Inspector)
    public void ClearAllGameData()
    {
        Debug.Log("Attempting to clear all game data...");
        // Start the coroutine to handle the sequence of showing messages and clearing data
        StartCoroutine(ClearDataSequence());
    }

    // Coroutine to manage the sequence of displaying messages, performing data clearing, and fading out the canvas
    private IEnumerator ClearDataSequence()
    {
        // 1. Show "Clearing..." message with fade-in/out effect
        yield return StartCoroutine(FadeText(statusMessageText, "Clearing...", fadeDuration, displayDuration));

        // 2. Perform the actual data clearing operations
        Debug.Log("Performing data clearing...");
        PlayerPrefs.DeleteAll(); // Clears all PlayerPrefs data
        Debug.Log("PlayerPrefs cleared.");

        ClearCustomSavedFiles(); // Calls the method to clear custom saved files
        Debug.Log("All game data clearing process completed.");

        // 3. Show "SAVE DELETED!" message with fade-in/out effect
        yield return StartCoroutine(FadeText(statusMessageText, "SAVE DELETED!", fadeDuration, displayDuration));

        // 4. Wait for a specified delay and then start fading out the canvas
        if (canvasToClose != null)
        {
            Debug.Log($"Waiting {closeCanvasDelay} seconds before fading out canvas: {canvasToClose.name}");
            yield return new WaitForSeconds(closeCanvasDelay);
            yield return StartCoroutine(FadeCanvasOut(canvasToClose, fadeDuration)); // Use fadeDuration for canvas fade
            Debug.Log($"Canvas '{canvasToClose.name}' faded out and closed.");
        }
        else
        {
            Debug.LogWarning("No canvas assigned to 'canvasToClose' field, skipping canvas closing.");
        }

        // Optional: After clearing, you might want to reload the scene or restart the game
        // to ensure all systems reflect the cleared state.
        // Uncomment the line below if you want to reload the current scene:
        // UnityEngine.SceneManagement.SceneManager.LoadScene(
        //     UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
        // );
    }

    // Coroutine to fade a TMP_Text component in and out with a given message
    private IEnumerator FadeText(TMP_Text textComponent, string message, float fadeTime, float displayTime)
    {
        textComponent.text = message; // Set the text content
        Color originalColor = textComponent.color; // Get the original color (excluding alpha)
        float startAlpha = 0f;
        float endAlpha = 1f;

        // --- Fade In ---
        float timer = 0f;
        while (timer < fadeTime)
        {
            timer += Time.deltaTime; // Increment timer by the time passed since last frame
            // Lerp (Linear Interpolation) the alpha value from startAlpha to endAlpha
            float alpha = Mathf.Lerp(startAlpha, endAlpha, timer / fadeTime);
            textComponent.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
            yield return null; // Wait for the next frame
        }
        // Ensure the text is fully opaque after fading in
        textComponent.color = new Color(originalColor.r, originalColor.g, originalColor.b, endAlpha);

        // --- Display for a duration ---
        yield return new WaitForSeconds(displayTime); // Keep the text fully visible for this duration

        // --- Fade Out ---
        timer = 0f;
        while (timer < fadeTime)
        {
            timer += Time.deltaTime; // Increment timer
            // Lerp the alpha value from endAlpha back to startAlpha
            float alpha = Mathf.Lerp(endAlpha, startAlpha, timer / fadeTime);
            textComponent.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
            yield return null; // Wait for the next frame
        }
        // Ensure the text is fully transparent after fading out
        textComponent.color = new Color(originalColor.r, originalColor.g, originalColor.b, startAlpha);
    }

    // New Coroutine to fade out a GameObject (assumes it has a CanvasGroup)
    private IEnumerator FadeCanvasOut(GameObject canvasGameObject, float fadeTime)
    {
        CanvasGroup canvasGroup = canvasGameObject.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            Debug.LogError($"Canvas '{canvasGameObject.name}' does not have a CanvasGroup component. Cannot fade out. Deactivating directly.");
            canvasGameObject.SetActive(false);
            yield break; // Exit the coroutine
        }

        float startAlpha = canvasGroup.alpha;
        float endAlpha = 0f;
        float timer = 0f;

        while (timer < fadeTime)
        {
            timer += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, timer / fadeTime);
            yield return null;
        }
        canvasGroup.alpha = endAlpha; // Ensure it's fully transparent

        // After fading, deactivate the GameObject
        canvasGameObject.SetActive(false);
    }

    // Method to clear custom saved files, typically found in Application.persistentDataPath
    private void ClearCustomSavedFiles()
    {
        string persistentPath = Application.persistentDataPath;
        Debug.Log($"Checking for custom saved files in: {persistentPath}");

        try
        {
            // Check if the persistent data directory exists
            if (Directory.Exists(persistentPath))
            {
                // Delete all files directly within the persistentDataPath
                string[] files = Directory.GetFiles(persistentPath);
                foreach (string file in files)
                {
                    // IMPORTANT: Add checks here if you only want to delete specific file types
                    // For example: if (file.EndsWith(".sav") || file.EndsWith(".json"))
                    File.Delete(file);
                    Debug.Log($"Deleted file: {file}");
                }

                // Delete all subdirectories within the persistentDataPath recursively
                string[] directories = Directory.GetDirectories(persistentPath);
                foreach (string dir in directories)
                {
                    Directory.Delete(dir, true); // 'true' means recursive deletion
                    Debug.Log($"Deleted directory: {dir}");
                }
                Debug.Log("Custom saved files (if any) in persistentDataPath cleared.");
            }
            else
            {
                Debug.LogWarning("Persistent data path does not exist, no custom files to clear.");
            }
        }
        catch (System.Exception e)
        {
            // Log any errors that occur during file clearing
            Debug.LogError($"Error clearing custom saved files: {e.Message}");
        }

        // If you save data to other locations (e.g., StreamingAssets, custom paths),
        // add additional logic here to clear those as well.
    }
}