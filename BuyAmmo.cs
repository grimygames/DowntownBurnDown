using UnityEngine;
using TMPro;
using System.Collections; // Required for Coroutines

public class BuyAmmo : MonoBehaviour
{
    private const string AmmoSaveKey = "PlayerAmmo";
    public int ammoToAdd = 50;
    public int cost = 50;
    public TextMeshProUGUI ammoFullText;    // Reference to the "Ammo Full" TextMeshPro Text object
    public TextMeshProUGUI ammoBoughtText;  // Reference to the "Ammo Bought" TextMeshPro Text object
    public TextMeshProUGUI notEnoughScoreText; // Reference to the "Not Enough Score" TextMeshPro Text object
    public AmmoDisplay ammoDisplay;           // Reference to the AmmoDisplay script

    private void Start()
    {
        // Ensure all text objects are initially invisible
        if (ammoFullText != null)
        {
            ammoFullText.alpha = 0f;
        }
        if (ammoBoughtText != null)
        {
            ammoBoughtText.alpha = 0f;
        }
        if (notEnoughScoreText != null)
        {
            notEnoughScoreText.alpha = 0f; // Initialize notEnoughScoreText to invisible
        }

        // Find the AmmoDisplay script if it's not manually assigned
        if (ammoDisplay == null)
        {
            ammoDisplay = FindObjectOfType<AmmoDisplay>();
            if (ammoDisplay == null)
            {
                Debug.LogError("AmmoDisplay script not found in the scene!");
            }
        }
    }

    public void PurchaseAmmo()
    {
        // Get the current score from PlayerPrefs
        int currentScore = PlayerPrefs.GetInt("Score", 0);
        // Get the current ammo count
        int currentAmmo = PlayerPrefs.GetInt(AmmoSaveKey, 0);

        // Check if the player has enough ammo (using the max from AmmoDisplay)
        if (currentAmmo >= ammoDisplay.maxAmmoSlots)
        {
            // Show "Ammo Full" message
            if (ammoFullText != null)
            {
                StartCoroutine(FadeInAndOut(ammoFullText));
            }
            else
            {
                Debug.LogWarning("Ammo Full TextMeshProUGUI object is not assigned in the inspector!");
            }
            return; // Stop the purchase
        }

        // Check if the player has enough score
        if (currentScore >= cost)
        {
            // Deduct the cost from the score
            PlayerPrefs.SetInt("Score", currentScore - cost);
            PlayerPrefs.Save();

            // Add the purchased ammo
            currentAmmo += ammoToAdd;
            currentAmmo = Mathf.Clamp(currentAmmo, 0, ammoDisplay.maxAmmoSlots); // Ensure it doesn't exceed max slots

            // Save the updated ammo count
            PlayerPrefs.SetInt(AmmoSaveKey, currentAmmo);
            PlayerPrefs.Save();

            Debug.Log($"Purchased {ammoToAdd} ammo for {cost} score. Current Score: {PlayerPrefs.GetInt("Score", 0)}, Ammo: {PlayerPrefs.GetInt(AmmoSaveKey, 0)}");

            // Update the ammo display
            if (ammoDisplay != null)
            {
                ammoDisplay.OnAmmoChanged();
            }

            // Show "Ammo Bought" message
            if (ammoBoughtText != null)
            {
                StartCoroutine(FadeInAndOut(ammoBoughtText));
            }
            else
            {
                Debug.LogWarning("Ammo Bought TextMeshProUGUI object is not assigned in the inspector!");
            }
        }
        else
        {
            Debug.Log("Not enough score to purchase ammo.");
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