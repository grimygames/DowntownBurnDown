using UnityEngine;
using TMPro;
using System.Collections;

public class BuyMolotov : MonoBehaviour
{
    private const string MolotovSaveKey = "PlayerMolotov";
    public int molotovToAdd = 1; // Buying one at a time
    public int costFull = 100;       // Cost with 0 molotovs
    public int costOne = 60;       // Cost with 1 molotov
    public int costTwo = 40;       // Cost with 2 molotovs
    public TextMeshProUGUI molotovFullText;
    public TextMeshProUGUI molotovBoughtText;
    public TextMeshProUGUI notEnoughScoreText; // New: Reference to the "Not Enough Score" TextMeshPro Text object
    public int maxMolotov = 3; // Max molotovs the player can carry
    public MolotovDisplay molotovDisplay; // Reference to the MolotovDisplay script

    private void Start()
    {
        // Ensure all text objects are initially invisible
        if (molotovFullText != null)
        {
            molotovFullText.alpha = 0f;
        }
        if (molotovBoughtText != null)
        {
            molotovBoughtText.alpha = 0f;
        }
        if (notEnoughScoreText != null) // Initialize notEnoughScoreText to invisible
        {
            notEnoughScoreText.alpha = 0f;
        }

        // Find the MolotovDisplay script if it's not manually assigned
        if (molotovDisplay == null)
        {
            molotovDisplay = FindObjectOfType<MolotovDisplay>();
            if (molotovDisplay == null)
            {
                Debug.LogError("MolotovDisplay script not found in the scene!");
            }
        }
    }

    public void PurchaseMolotov()
    {
        // Get the current score from PlayerPrefs
        int currentScore = PlayerPrefs.GetInt("Score", 0);
        // Get the current molotov count
        int currentMolotov = PlayerPrefs.GetInt(MolotovSaveKey, 0);

        // Check if the player has enough molotovs
        if (currentMolotov >= maxMolotov)
        {
            // Show "Molotov Full" message
            if (molotovFullText != null)
            {
                StartCoroutine(FadeInAndOut(molotovFullText));
            }
            else
            {
                Debug.LogWarning("Molotov Full TextMeshProUGUI object is not assigned in the inspector!");
            }
            return; // Stop the purchase
        }

        // Determine the cost based on current molotov count
        int currentCost = costFull; // Default cost
        if (currentMolotov == 1)
        {
            currentCost = costOne;
        }
        else if (currentMolotov == 2)
        {
            currentCost = costTwo;
        }

        // Check if the player has enough score
        if (currentScore >= currentCost)
        {
            // Deduct the cost from the score
            PlayerPrefs.SetInt("Score", currentScore - currentCost);
            PlayerPrefs.Save();

            // Add the purchased molotov. We are adding 1.
            currentMolotov += molotovToAdd;
            //clamp molotov
            currentMolotov = Mathf.Min(currentMolotov, maxMolotov);

            // Save the updated molotov count
            PlayerPrefs.SetInt(MolotovSaveKey, currentMolotov);
            PlayerPrefs.Save();

            Debug.Log($"Purchased {molotovToAdd} molotov for {currentCost} score. Current Score: {PlayerPrefs.GetInt("Score", 0)}, Molotovs: {PlayerPrefs.GetInt(MolotovSaveKey, 0)}");
            // Optionally provide visual feedback

            // Update the molotov display
            if (molotovDisplay != null)
            {
                molotovDisplay.OnMolotovChanged();
            }

            // Show "Molotov Bought" message
            if (molotovBoughtText != null)
            {
                StartCoroutine(FadeInAndOut(molotovBoughtText));
            }
            else
            {
                Debug.LogWarning("Molotov Bought TextMeshProUGUI object is not assigned in the inspector!");
            }
        }
        else
        {
            Debug.Log("Not enough score to purchase molotovs.");
            // Show "Not Enough Score" message
            if (notEnoughScoreText != null)
            {
                StartCoroutine(FadeInAndOut(notEnoughScoreText));
            }
            else
            {
                Debug.LogWarning("Not Enough Score TextMeshProUGUI object is not assigned in the inspector!");
            }
        }
    }

    // Coroutine to fade in and fade out the TextMeshPro text
    private IEnumerator FadeInAndOut(TextMeshProUGUI text)
    {
        // Prevent multiple coroutines from running on the same text simultaneously
        if (text.color.a > 0f) // If text is already visible, stop existing coroutine
        {
            StopAllCoroutines(); // Or stop the specific coroutine if you have a way to track it
            text.alpha = 0f; // Reset to invisible before starting new fade
        }

        // Fade in
        float duration = 0.5f; // Adjust for fade speed
        float time = 0f;
        Color startColor = text.color;
        Color endColor = startColor;
        endColor.a = 1f; // Fully opaque

        while (time < duration)
        {
            time += Time.deltaTime;
            text.color = Color.Lerp(startColor, endColor, time / duration);
            yield return null;
        }
        text.color = endColor; // Ensure it's fully opaque

        yield return new WaitForSeconds(1.5f); // Display for 1.5 seconds

        // Fade out
        time = 0f;
        startColor = endColor;
        endColor.a = 0f; // Fully transparent

        while (time < duration)
        {
            time += Time.deltaTime;
            text.color = Color.Lerp(startColor, endColor, time / duration);
            yield return null;
        }
        text.color = endColor; // Ensure it's fully transparent
    }
}