using UnityEngine;
using UnityEngine.UI;
using System.Collections; // Required for Coroutines
using TMPro; // Required for TextMeshPro

public class BusPassButtonManager : MonoBehaviour
{
    [Header("UI Elements")]
    [Tooltip("The TextMeshProUGUI component to display the current score.")]
    public TextMeshProUGUI scoreDisplayText; // Assign your score display TextMeshPro UI element here
    [Tooltip("The TextMeshProUGUI component to display feedback messages (e.g., 'not enough money', 'Bus pass bought').")]
    public TextMeshProUGUI feedbackText;     // Assign your feedback TextMeshPro UI element here
    [Tooltip("The Button component that will be enabled after a successful purchase.")]
    public Button buttonToEnable; // Assign the other button you want to enable here
    [Tooltip("The Button component that this script is attached to (the 'Buy Bus Pass' button).")]
    public Button thisButton;     // Assign this button itself here (or leave null if attached directly to the button GameObject)

    [Header("Purchase Settings")]
    [Tooltip("The cost of the bus pass.")]
    public int busPassCost = 100;
    [Tooltip("The duration of the fade in/out animation for feedback text.")]
    public float fadeDuration = 1.0f; // Duration for fading text

    private const string PLAYERPREF_SCORE_KEY = "Score";
    private const string PLAYERPREF_BUTTON_DELETED_KEY = "BusPassButtonDeleted";

    void Start()
    {


        // Check if the button was previously deleted
        if (PlayerPrefs.GetInt(PLAYERPREF_BUTTON_DELETED_KEY, 0) == 1)
        {
            Debug.Log("Bus Pass Button was previously deleted. Destroying it now.");
            Destroy(this.gameObject); // Destroy the GameObject this script is on
            return; // Exit Start to prevent further execution for this destroyed object
        }

        // Ensure the feedback text is initially transparent
        if (feedbackText != null)
        {
            Color initialColor = feedbackText.color;
            initialColor.a = 0;
            feedbackText.color = initialColor;
        }

        // Make sure the button to enable is initially disabled
        if (buttonToEnable != null)
        {
            buttonToEnable.interactable = false;
        }

        UpdateScoreDisplay(); // Update score display on start
    }

    // This method will be called when the button is clicked
    public void OnBuyBusPassClicked()
    {
        int currentScore = PlayerPrefs.GetInt(PLAYERPREF_SCORE_KEY, 0); // Get current score

        if (currentScore >= busPassCost)
        {
            // Enough money
            currentScore -= busPassCost; // Subtract cost
            PlayerPrefs.SetInt(PLAYERPREF_SCORE_KEY, currentScore); // Save new score
            PlayerPrefs.Save(); // Persist changes to disk

            UpdateScoreDisplay(); // Update score display

            // Display "Bus pass bought" message
            StartCoroutine(FadeText(feedbackText, "Bus pass bought", fadeDuration, false));

            // Enable the other button
            if (buttonToEnable != null)
            {
                buttonToEnable.interactable = true;
                Debug.Log("Other button enabled.");
            }

            // Delete this button and save its deleted status
            if (thisButton != null)
            {
                PlayerPrefs.SetInt(PLAYERPREF_BUTTON_DELETED_KEY, 1); // Mark as deleted
                PlayerPrefs.Save(); // Persist changes
                Destroy(thisButton.gameObject); // Destroy the button GameObject
                Debug.Log("Bus Pass Button destroyed and deletion status saved.");
            }
            else
            {
                Debug.LogWarning("This Button reference is not set. Cannot destroy it.");
            }
        }
        else
        {
            // Not enough money
            StartCoroutine(FadeText(feedbackText, "Not enough money!", fadeDuration, true));
            Debug.Log("Not enough money to buy bus pass. Current score: " + currentScore);
        }
    }

    // Coroutine for fading TextMeshProUGUI in and out
    IEnumerator FadeText(TextMeshProUGUI targetText, string message, float duration, bool fadeOut)
    {
        if (targetText == null) yield break; // Exit if text component is not assigned

        targetText.text = message; // Set the message
        targetText.color = new Color(targetText.color.r, targetText.color.g, targetText.color.b, 0); // Start fully transparent

        // Fade In
        float timer = 0f;
        while (timer < duration)
        {
            timer += Time.deltaTime;
            float alpha = Mathf.Lerp(0, 1, timer / duration);
            targetText.color = new Color(targetText.color.r, targetText.color.g, targetText.color.b, alpha);
            yield return null;
        }
        targetText.color = new Color(targetText.color.r, targetText.color.g, targetText.color.b, 1); // Ensure fully opaque

        if (fadeOut)
        {
            yield return new WaitForSeconds(1.5f); // Wait for a moment before fading out

            // Fade Out
            timer = 0f;
            while (timer < duration)
            {
                timer += Time.deltaTime;
                float alpha = Mathf.Lerp(1, 0, timer / duration);
                targetText.color = new Color(targetText.color.r, targetText.color.g, targetText.color.b, alpha);
                yield return null;
            }
            targetText.color = new Color(targetText.color.r, targetText.color.g, targetText.color.b, 0); // Ensure fully transparent
            targetText.text = ""; // Clear the text after fading out
        }
    }

    // Updates the score display text
    void UpdateScoreDisplay()
    {
        if (scoreDisplayText != null)
        {
            scoreDisplayText.text = "Score: " + PlayerPrefs.GetInt(PLAYERPREF_SCORE_KEY, 0).ToString();
        }
    }

    // Optional: Reset PlayerPrefs for testing (you can call this from another button or a debug script)
    public void ResetPlayerPrefs()
    {
        PlayerPrefs.DeleteKey(PLAYERPREF_SCORE_KEY);
        PlayerPrefs.DeleteKey(PLAYERPREF_BUTTON_DELETED_KEY);
        PlayerPrefs.Save();
        Debug.Log("PlayerPrefs for score and button deletion reset.");
        // You might want to reload the scene or re-enable the button manually after reset for testing
    }
}