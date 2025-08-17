using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System; // Required for the Action type
using TMPro; // Required for TextMeshPro

/// <summary>
/// Manages UI elements, specifically the item swap window.
/// Pauses the game and provides animated feedback.
/// </summary>
public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Swap Window Components")]
    [Tooltip("The parent GameObject of the swap UI panel.")]
    public GameObject swapWindow;
    [Tooltip("The UI Image element that will show the player's current item.")]
    public Image currentItemImage;
    [Tooltip("The UI Image element that will show the new item from the ground.")]
    public Image newItemImage;
    [Tooltip("The button the player clicks to confirm the swap.")]
    public Button confirmButton;
    [Tooltip("The button the player clicks to cancel the swap.")]
    public Button cancelButton;

    [Header("Feedback")]
    [Tooltip("The TextMeshPro element for displaying feedback like 'Swapped!' or 'Cancelled'.")]
    public TextMeshProUGUI feedbackText;

    private CanvasGroup swapWindowCanvasGroup;
    private CanvasGroup feedbackCanvasGroup;
    private Action onConfirmAction;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); }
        else { Instance = this; }

        // Get CanvasGroup components for fading.
        if (swapWindow != null)
        {
            swapWindowCanvasGroup = swapWindow.GetComponent<CanvasGroup>() ?? swapWindow.AddComponent<CanvasGroup>();
        }
        if (feedbackText != null)
        {
            // Corrected line: AddComponent must be called on the .gameObject
            feedbackCanvasGroup = feedbackText.GetComponent<CanvasGroup>() ?? feedbackText.gameObject.AddComponent<CanvasGroup>();
        }
    }

    void Start()
    {
        // Ensure UI is hidden and ready at the start.
        if (swapWindow != null)
        {
            swapWindowCanvasGroup.alpha = 0;
            swapWindow.SetActive(false);
            confirmButton.onClick.AddListener(OnConfirmSwap);
            cancelButton.onClick.AddListener(OnCancelSwap);
        }
        if (feedbackCanvasGroup != null)
        {
            feedbackCanvasGroup.alpha = 0;
        }
    }

    /// <summary>
    /// Fades in the swap dialog and pauses the game.
    /// </summary>
    public void ShowSwapDialog(ItemData newItem, InventoryItem itemToReplace, Action onConfirm)
    {
        if (swapWindow == null) return;

        Time.timeScale = 0f;
        this.onConfirmAction = onConfirm;
        newItemImage.sprite = newItem.itemSprite;
        currentItemImage.sprite = itemToReplace.itemSprite;

        swapWindow.SetActive(true);
        StartCoroutine(FadeCanvasGroup(swapWindowCanvasGroup, 1f, 0.3f));
    }

    private void OnConfirmSwap()
    {
        onConfirmAction?.Invoke();
        StartCoroutine(ShowFeedbackAndClose("Swapped!"));
    }

    private void OnCancelSwap()
    {
        StartCoroutine(ShowFeedbackAndClose("Cancelled"));
    }

    /// <summary>
    /// Displays a message, waits, then fades out the entire panel.
    /// </summary>
    private IEnumerator ShowFeedbackAndClose(string message)
    {
        // Disable buttons to prevent clicking again.
        confirmButton.interactable = false;
        cancelButton.interactable = false;

        // Set the message and fade it in.
        if (feedbackText != null)
        {
            feedbackText.text = message;
            yield return StartCoroutine(FadeCanvasGroup(feedbackCanvasGroup, 1f, 0.3f));
            
            // Wait for a moment so the player can read the message.
            yield return new WaitForSecondsRealtime(1f);

            // Fade the message back out.
            yield return StartCoroutine(FadeCanvasGroup(feedbackCanvasGroup, 0f, 0.3f));
        }

        // Now, hide the entire panel and unpause.
        HideSwapDialog();
    }

    /// <summary>
    /// Hides the swap dialog and unpauses the game.
    /// </summary>
    private void HideSwapDialog()
    {
        Time.timeScale = 1f;

        StartCoroutine(FadeCanvasGroup(swapWindowCanvasGroup, 0f, 0.3f, () => {
            swapWindow.SetActive(false);
            // Re-enable buttons for the next time the window appears.
            confirmButton.interactable = true;
            cancelButton.interactable = true;
        }));
    }

    /// <summary>
    /// Fades a CanvasGroup's alpha. Uses unscaled time to work even when the game is paused.
    /// </summary>
    private IEnumerator FadeCanvasGroup(CanvasGroup cg, float targetAlpha, float duration, Action onComplete = null)
    {
        if (cg == null) yield break;

        float time = 0;
        float startAlpha = cg.alpha;
        while (time < duration)
        {
            time += Time.unscaledDeltaTime;
            cg.alpha = Mathf.Lerp(startAlpha, targetAlpha, time / duration);
            yield return null;
        }
        cg.alpha = targetAlpha;
        onComplete?.Invoke();
    }
}
