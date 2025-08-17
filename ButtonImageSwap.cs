using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems; // Required for event interfaces

public class ButtonImageSwap : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Button targetButton;     // Assign your Button in the Inspector
    public Sprite hoverSprite;      // Assign the sprite to show on hover
    private Sprite originalSprite;  // To store the Button's original sprite

    void Start()
    {
        // Ensure the targetButton is assigned
        if (targetButton == null)
        {
            targetButton = GetComponent<Button>();
        }

        // Store the original sprite of the button
        if (targetButton != null)
        {
            originalSprite = targetButton.image.sprite;
        }
        else
        {
            Debug.LogError("Target Button is not assigned and couldn't be found on this GameObject.");
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        // This method is called when the mouse pointer enters the Button
        if (targetButton != null && hoverSprite != null)
        {
            targetButton.image.sprite = hoverSprite;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        // This method is called when the mouse pointer exits the Button
        if (targetButton != null && originalSprite != null)
        {
            targetButton.image.sprite = originalSprite;
        }
    }
}