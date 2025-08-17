using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;

public class OscillatingButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Oscillation Settings")]
    [Tooltip("The vertical distance the button moves up and down.")]
    public float oscillationDistance = 10f;
    [Tooltip("The time it takes for one full up-and-down cycle.")]
    public float oscillationSpeed = 2f;
    [Tooltip("The easing type for the oscillation movement.")]
    public LeanTweenType oscillationEaseType = LeanTweenType.easeInOutSine;

    [Header("Hover Settings")]
    [Tooltip("The time it takes for the button to slow to a stop on hover.")]
    public float hoverDecelerationTime = 0.5f;
    [Tooltip("The easing type for the deceleration on hover.")]
    public LeanTweenType hoverDecelerationEaseType = LeanTweenType.easeOutQuad;
    [Tooltip("The time it takes for the button to resume oscillation after hover.")]
    public float hoverResumeTime = 0.5f;
    [Tooltip("The easing type for resuming oscillation.")]
    public LeanTweenType hoverResumeEaseType = LeanTweenType.easeInQuad;

    private RectTransform rectTransform;
    private Vector2 originalPosition;
    private bool isHovering = false;
    private LTDescr currentTween;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        originalPosition = rectTransform.anchoredPosition;
    }

    void OnEnable()
    {
        StartOscillation();
    }

    void OnDisable()
    {
        if (currentTween != null)
        {
            LeanTween.cancel(gameObject);
            currentTween = null;
        }
    }

    private void StartOscillation()
    {
        if (currentTween != null)
        {
            LeanTween.cancel(gameObject);
        }

        // Move up
        currentTween = LeanTween.moveY(rectTransform, originalPosition.y + oscillationDistance, oscillationSpeed / 2f)
            .setEase(oscillationEaseType)
            .setOnComplete(() =>
            {
                // Move down
                currentTween = LeanTween.moveY(rectTransform, originalPosition.y - oscillationDistance, oscillationSpeed / 2f)
                    .setEase(oscillationEaseType)
                    .setOnComplete(() =>
                    {
                        // After one full cycle, restart if not hovering
                        if (!isHovering && isActiveAndEnabled)
                        {
                            StartOscillation();
                        }
                        else if (isHovering && isActiveAndEnabled)
                        {
                            // If we just finished a cycle and are now hovering, stop
                            StopOscillationSmoothly();
                        }
                    });
            });
    }

    private void StopOscillationSmoothly()
    {
        if (currentTween != null)
        {
            LeanTween.cancel(gameObject);
        }

        // Move to the original Y position smoothly
        currentTween = LeanTween.moveY(rectTransform, originalPosition.y, hoverDecelerationTime)
            .setEase(hoverDecelerationEaseType)
            .setOnComplete(() =>
            {
                // Ensure it stays at original position if still hovering
                if (isHovering)
                {
                    rectTransform.anchoredPosition = originalPosition;
                }
            });
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovering = true;
        StopOscillationSmoothly();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovering = false;
        // Wait for a brief moment before resuming to prevent erratic behavior if mouse quickly re-enters
        LeanTween.delayedCall(gameObject, 0.1f, () =>
        {
            if (!isHovering && isActiveAndEnabled) // Double check if still not hovering
            {
                // Resume oscillation, potentially from current position or snap to original Y before starting
                // For a smooth resume, we'll just start a new oscillation from the current Y,
                // but it will aim for the original position for the 'up' or 'down' target.
                // A better approach here is to ease back to original and then start oscillation.
                LeanTween.moveY(rectTransform, originalPosition.y, hoverResumeTime)
                    .setEase(hoverResumeEaseType)
                    .setOnComplete(() =>
                    {
                        StartOscillation();
                    });
            }
        });
    }
}