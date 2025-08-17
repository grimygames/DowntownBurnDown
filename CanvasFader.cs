using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class CanvasFader : MonoBehaviour
{
    public float fadeDuration = 0.5f;
    public AnimationCurve fadeCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    private CanvasGroup canvasGroup;
    private Coroutine fadeCoroutine;

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            Debug.LogError("CanvasFader requires a CanvasGroup component on the same GameObject!");
            enabled = false;
        }
    }

    void OnEnable()
    {
        if (canvasGroup != null)
        {
            // Start fading in when enabled
            StartFade(canvasGroup.alpha, 1f, true); // Pass 'true' for activating GameObject at end
        }
    }

    // OnDisable() will no longer directly start a fade
    // The fade-out will be triggered by a public method before setting inactive.
    // void OnDisable()
    // {
    //     // THIS IS THE PROBLEM LINE WHEN THE GAMEOBJECT IS DISABLED DIRECTLY
    //     if (canvasGroup != null)
    //     {
    //         StartFade(canvasGroup.alpha, 0f);
    //     }
    // }

    // Public method to initiate fade-out AND deactivate the GameObject
    public void FadeOutAndDeactivate()
    {
        if (canvasGroup != null)
        {
            StartFade(canvasGroup.alpha, 0f, false); // Pass 'false' for deactivating GameObject at end
        }
    }

    // Added a boolean parameter to control GameObject activation/deactivation
    public void StartFade(float startAlpha, float endAlpha, bool activateGameObjectAtEnd)
    {
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
        }
        fadeCoroutine = StartCoroutine(FadeCanvas(startAlpha, endAlpha, activateGameObjectAtEnd));
    }

    private IEnumerator FadeCanvas(float startAlpha, float endAlpha, bool activateGameObjectAtEnd)
    {
        float timer = 0f;

        // Only set initial alpha if it's different from the current to avoid a pop
        if (canvasGroup.alpha != startAlpha)
        {
            canvasGroup.alpha = startAlpha;
        }

        // Ensure interactability/raycasts are set correctly at the start of the fade
        // If we are fading IN (endAlpha > 0), enable interaction immediately
        if (endAlpha > 0f)
        {
            canvasGroup.blocksRaycasts = true;
            canvasGroup.interactable = true;
        }
        else // If we are fading OUT (endAlpha == 0), keep interaction enabled until fade complete
        {
            canvasGroup.blocksRaycasts = true;
            canvasGroup.interactable = true;
        }


        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            float progress = Mathf.Clamp01(timer / fadeDuration);
            float easedProgress = fadeCurve.Evaluate(progress);

            canvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, easedProgress);
            yield return null;
        }

        // Ensure final alpha is set precisely
        canvasGroup.alpha = endAlpha;

        // Adjust interaction after the fade is complete
        if (endAlpha == 0f)
        {
            canvasGroup.blocksRaycasts = false; // Prevent interactions when fully transparent
            canvasGroup.interactable = false;
        }
        else if (endAlpha == 1f)
        {
            canvasGroup.blocksRaycasts = true; // Allow interactions when fully opaque
            canvasGroup.interactable = true;
        }

        // Handle GameObject activation/deactivation AFTER the fade is complete
        if (endAlpha == 0f && !activateGameObjectAtEnd) // If fading out AND told to deactivate
        {
            gameObject.SetActive(false); // Deactivate the GameObject here!
        }
        else if (endAlpha == 1f && activateGameObjectAtEnd) // If fading in AND told to activate
        {
            // This might not be strictly necessary as OnEnable would have been called already,
            // but it's here for completeness if you ever use this method to activate.
            gameObject.SetActive(true);
        }
    }

    // Public methods to manually trigger fade in/out without direct GameObject activation control
    public void FadeIn()
    {
        StartFade(canvasGroup.alpha, 1f, true); // Assume activate at end for explicit FadeIn
    }

    public void FadeOut()
    {
        StartFade(canvasGroup.alpha, 0f, false); // Assume deactivate at end for explicit FadeOut
    }
}