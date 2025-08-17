using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class openInventory : MonoBehaviour
{
    public RawImage clickableRawImage;
    public RawImage image1;
    public RawImage image2;
    public CanvasGroup targetCanvasGroup; // Use CanvasGroup for fading
    public float fadeDuration = 0.5f; // Duration of the fade

    private bool canvasActive = false;
    private bool imageSwapped = false;

    void Start()
    {
        if (clickableRawImage == null || image1 == null || image2 == null || targetCanvasGroup == null)
        {
            Debug.LogError("RawImageSwap: One or more RawImages or CanvasGroup are not assigned!");
            return;
        }

        Button button = clickableRawImage.GetComponent<Button>();
        if (button == null)
        {
            button = clickableRawImage.gameObject.AddComponent<Button>();
        }

        button.onClick.AddListener(SwapImages);
        targetCanvasGroup.alpha = 0f; // Initially invisible
        targetCanvasGroup.gameObject.SetActive(false); // Initially disabled
        image2.gameObject.SetActive(false);
        image1.gameObject.SetActive(true);
    }

    void SwapImages()
    {
        if (!imageSwapped)
        {
            image1.gameObject.SetActive(false);
            image2.gameObject.SetActive(true);
            imageSwapped = true;
        }
        else
        {
            image1.gameObject.SetActive(true);
            image2.gameObject.SetActive(false);
            imageSwapped = false;
        }

        if (!canvasActive)
        {
            targetCanvasGroup.gameObject.SetActive(true);
            StartCoroutine(FadeCanvas(1f)); // Fade in
            canvasActive = true;
        }
        else
        {
            StartCoroutine(FadeCanvas(0f)); // Fade out
            canvasActive = false;
        }
    }

    IEnumerator FadeCanvas(float targetAlpha)
    {
        float startAlpha = targetCanvasGroup.alpha;
        float time = 0f;

        while (time < fadeDuration)
        {
            targetCanvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, time / fadeDuration);
            time += Time.deltaTime;
            yield return null;
        }

        targetCanvasGroup.alpha = targetAlpha; // Ensure final alpha is set
        if(targetAlpha == 0f)
        {
            targetCanvasGroup.gameObject.SetActive(false);
        }
    }
}