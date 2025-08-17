using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// This script goes on each gift button prefab. It manages the particle effect
/// and clears its "new" status when clicked.
/// </summary>
public class GiftButton : MonoBehaviour
{
    // This will be set by the GiftSpawner when the button is created.
    [HideInInspector]
    public GameObject particleEffectInstance;

    [HideInInspector]
    public int spawnPointIndex = -1;

    private const string IsNewGiftKeyPrefix = "isNewGift_";

    /// <summary>
    /// This method should be called from the button's OnClick() event in the Inspector.
    /// </summary>
    public void OnGiftClicked()
    {
        Debug.Log($"Gift button at index {spawnPointIndex} was clicked.");

        // Destroy the particle effect when the button is clicked.
        if (particleEffectInstance != null)
        {
            Destroy(particleEffectInstance);
        }

        // Mark this gift as no longer "new".
        if (spawnPointIndex != -1)
        {
            PlayerPrefs.SetInt(IsNewGiftKeyPrefix + spawnPointIndex, 0);
            PlayerPrefs.Save();
        }

        // --- ADD YOUR REWARD LOGIC HERE ---
        // For example, give the player coins, open a new window, etc.
        // After the reward is given, you might want to destroy the button itself:
        // Destroy(gameObject);
    }
}
