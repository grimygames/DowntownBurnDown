using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class CameraPan : MonoBehaviour
{
    public float moveSpeed = 100f; 
	public float movePosition = 100f;// Public variable to adjust speed in the Inspector
    private RectTransform rectTransform;

    void Start()
    {
        // Get the RectTransform component of this GameObject (the Raw Image)
        rectTransform = GetComponent<RectTransform>();

        if (rectTransform != null)
        {
            // Calculate the target position (current position - 100 pixels on the x-axis)
            Vector2 targetPosition = rectTransform.anchoredPosition - new Vector2(movePosition, 0f);

            // Start moving towards the target position
            StartCoroutine(MoveOverSeconds(rectTransform, targetPosition, 1f / moveSpeed));
        }
        else
        {
            Debug.LogError("Raw Image GameObject does not have a RectTransform component!");
        }
    }

    // Coroutine to move the RectTransform over a specified duration
    private System.Collections.IEnumerator MoveOverSeconds(RectTransform transformToMove, Vector2 target, float duration)
    {
        float counter = 0;
        Vector2 startPosition = transformToMove.anchoredPosition;

        while (counter < duration)
        {
            counter += Time.deltaTime;
            transformToMove.anchoredPosition = Vector2.Lerp(startPosition, target, counter / duration);
            yield return null;
        }
    }
}