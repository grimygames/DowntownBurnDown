using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GangStatusController : MonoBehaviour
{
    public Slider gangSlider;
    public RectTransform sliderCircleRectTransform; // Use RectTransform for UI elements
    public Sprite gang1CircleSprite;
    public Sprite gang2CircleSprite;
    public Sprite neutralCircleSprite;
    public float changeAmount = 5f;
    public TextMeshProUGUI gangStatusText;
    private const string GangStatusPrefKey = "gangStatus";
    private int currentGangStatus;

    void Start()
    {
        currentGangStatus = PlayerPrefs.GetInt(GangStatusPrefKey, 50);
        UpdateSliderUI();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        HandleGangCollision(collision.gameObject.tag);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        HandleGangCollision(other.tag);
    }

    void HandleGangCollision(string tag)
    {
        if (tag == "gang1")
        {
            ChangeGangStatus(-changeAmount);
        }
        else if (tag == "gang2")
        {
            ChangeGangStatus(changeAmount);
        }
    }

    public void ChangeGangStatus(float amount)
    {
        currentGangStatus = Mathf.Clamp(currentGangStatus + (int)amount, 0, 100);
        PlayerPrefs.SetInt(GangStatusPrefKey, currentGangStatus);
        PlayerPrefs.Save();
        UpdateSliderUI();
    }

    void UpdateSliderUI()
    {
        if (gangSlider != null && sliderCircleRectTransform != null)
        {
            gangSlider.value = currentGangStatus;

            // Calculate the position of the circle based on the slider value
            float sliderMinValue = gangSlider.minValue;
            float sliderMaxValue = gangSlider.maxValue;
            float normalizedValue = Mathf.InverseLerp(sliderMinValue, sliderMaxValue, currentGangStatus);
            float handlePositionX = Mathf.Lerp(gangSlider.handleRect.anchorMin.x * gangSlider.GetComponent<RectTransform>().rect.width,
                                              gangSlider.handleRect.anchorMax.x * gangSlider.GetComponent<RectTransform>().rect.width,
                                              normalizedValue);

            // Apply the new position to the circle sprite
            Vector3 newPosition = sliderCircleRectTransform.localPosition;
            newPosition.x = handlePositionX;
            sliderCircleRectTransform.localPosition = newPosition;

            // Update the text display
            if (gangStatusText != null)
            {
                gangStatusText.text = currentGangStatus.ToString();
            }
            else
            {
                Debug.LogWarning("Gang Status Text (TextMeshPro) is not assigned in the inspector!");
            }

            // Update the circle sprite and fill color
            if (currentGangStatus >= 1 && currentGangStatus <= 49)
            {
                gangSlider.fillRect.GetComponent<Image>().color = Color.red;
                if (gang1CircleSprite != null)
                {
                    GetComponent<Image>().sprite = gang1CircleSprite; // Assuming this script is on the GameObject with the Image component for the circle
                }
            }
            else if (currentGangStatus >= 51 && currentGangStatus <= 100)
            {
                gangSlider.fillRect.GetComponent<Image>().color = Color.blue;
                if (gang2CircleSprite != null)
                {
                    GetComponent<Image>().sprite = gang2CircleSprite; // Assuming this script is on the GameObject with the Image component for the circle
                }
            }
            else
            {
                gangSlider.fillRect.GetComponent<Image>().color = Color.white;
                if (neutralCircleSprite != null)
                {
                    GetComponent<Image>().sprite = neutralCircleSprite; // Assuming this script is on the GameObject with the Image component for the circle
                }
            }
        }
        else
        {
            if (gangSlider == null)
            {
                Debug.LogError("Gang Slider is not assigned in the inspector!");
            }
            if (sliderCircleRectTransform == null)
            {
                Debug.LogError("Slider Circle RectTransform is not assigned in the inspector!");
            }
        }

        // Removed redundant null checks for sprites
    }
}