using UnityEngine;
using UnityEngine.UI;


public class CrowdToleranceManager : MonoBehaviour
{
    [Header("Tolerance Settings")]
    [Tooltip("Maximum crowd tolerance value.")]
    public float maxTolerance = 100f;
    [Tooltip("Amount tolerance decreases when the player is hit.")]
    public float playerHitPenalty = 20f;
    [Tooltip("Amount tolerance increases when an enemy is hit.")]
    public float enemyHitReward = 15f;
    [Tooltip("Current crowd tolerance value.")]
    [SerializeField]
    private float currentTolerance;

    [Header("UI Elements")]
    [Tooltip("The Slider UI element to visualize crowd tolerance.")]
    public Slider toleranceSlider;
    [Tooltip("Array of Sprite images to change based on slider value (order from low to high tolerance).")]
    public Sprite[] toleranceImages;
    [Tooltip("The Image component of the slider.")]
    public Image sliderImage;

    [Header("Events")]
    [Tooltip("Event triggered when crowd tolerance reaches zero.")]
    public UnityEngine.Events.UnityEvent onCrowdAttack;

    private void Start()
    {
        // Initialize current tolerance at the maximum value
        currentTolerance = maxTolerance;
        // Ensure the slider is properly set up at the start
        if (toleranceSlider != null)
        {
            toleranceSlider.maxValue = maxTolerance;
            toleranceSlider.value = currentTolerance;
        }
        // Initialize the slider image if it exists
        UpdateSliderImage();
    }

    public void PlayerHit()
    {
        // Decrease the current tolerance
        currentTolerance -= playerHitPenalty;
        // Clamp the tolerance to ensure it doesn't go below zero
        currentTolerance = Mathf.Max(0f, currentTolerance);
        // Update the UI slider
        UpdateToleranceUI();
        // Check if the crowd attack should be triggered
        if (currentTolerance <= 0f)
        {
            onCrowdAttack.Invoke();
            Debug.Log("Crowd is attacking!");
            // Optionally, you might want to disable further tolerance changes or handle the attack state here.
        }
    }

    public void EnemyHit()
    {
        // Increase the current tolerance
        currentTolerance += enemyHitReward;
        // Clamp the tolerance to ensure it doesn't exceed the maximum
        currentTolerance = Mathf.Min(maxTolerance, currentTolerance);
        // Update the UI slider
        UpdateToleranceUI();
    }

    private void UpdateToleranceUI()
    {
        if (toleranceSlider != null)
        {
            toleranceSlider.value = currentTolerance;
            UpdateSliderImage();
        }
    }

    private void UpdateSliderImage()
    {
        if (sliderImage != null && toleranceImages != null && toleranceImages.Length > 0 && toleranceSlider != null)
        {
            float normalizedTolerance = toleranceSlider.normalizedValue; // Value between 0 and 1
            int imageIndex = Mathf.FloorToInt(normalizedTolerance * toleranceImages.Length);
            // Ensure the index is within the bounds of the array
            imageIndex = Mathf.Clamp(imageIndex, 0, toleranceImages.Length - 1);
            sliderImage.sprite = toleranceImages[imageIndex];
        }
    }
}
