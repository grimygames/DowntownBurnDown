using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PanRawImageAfterDelay : MonoBehaviour
{
    public RawImage targetRawImage;
    public float delayInSeconds = 5f;
    public float panDuration = 2f; // Duration of the panning animation
    public Vector2 panAmount = new Vector2(100f, 100f); // How much to pan the image

    private Canvas parentCanvas;
    private RectTransform rawImageRect;
    private Vector2 originalPosition;

    void Start()
    {
        // Ensure the targetRawImage is assigned
        if (targetRawImage == null)
        {
            Debug.LogError("Target RawImage is not assigned!");
            enabled = false; // Disable the script if the target is missing
            return;
        }

        // Get the parent Canvas of the RawImage
        parentCanvas = targetRawImage.canvas;
        if (parentCanvas == null)
        {
            Debug.LogError("Target RawImage must be a child of a Canvas!");
            enabled = false; // Disable if no parent Canvas
            return;
        }

        rawImageRect = targetRawImage.GetComponent<RectTransform>();
        originalPosition = rawImageRect.anchoredPosition;

        // Start the coroutine to delay the action
        StartCoroutine(BringToFrontAndPan());
    }

    IEnumerator BringToFrontAndPan()
    {
        // Wait for the specified delay
        yield return new WaitForSeconds(delayInSeconds);

        // Bring the target RawImage to the front
        targetRawImage.transform.SetAsLastSibling();

        Debug.Log($"{targetRawImage.name} brought to the front after {delayInSeconds} seconds.");

        // Start the panning coroutine
        StartCoroutine(PanImage());
    }

    IEnumerator PanImage()
    {
        float timeElapsed = 0;
        Vector2 startPosition = rawImageRect.anchoredPosition;
        Vector2 targetPosition = startPosition + panAmount;

        while (timeElapsed < panDuration)
        {
            rawImageRect.anchoredPosition = Vector2.Lerp(startPosition, targetPosition, timeElapsed / panDuration);
            timeElapsed += Time.deltaTime;
            yield return null;
        }

        rawImageRect.anchoredPosition = targetPosition; // Ensure the final position is exact
        Debug.Log($"{targetRawImage.name} panned out.");
    }
}