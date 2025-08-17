using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class warningPage : MonoBehaviour
{
    public TMP_Text[] textsToFade; // Array of TextMeshPro texts
    public float[] fadeInDelays; // Array of fade-in delays for each text
    public float fadeDuration = 1.0f; // Duration of the fade in/out
    public string nextSceneName; // Name of the next scene

    //private int currentTextIndex = 0;
    private bool isFadingOut = false;

    void Start()
    {
        if (textsToFade.Length != fadeInDelays.Length)
        {
            Debug.LogError("Number of texts and fade-in delays must match.");
            return;
        }

        foreach (TMP_Text text in textsToFade)
        {
            text.alpha = 0f; // Initially invisible
        }

        StartCoroutine(FadeInTexts());
    }

    void Update()
    {
        if (Input.anyKeyDown && !isFadingOut)
        {
            StartCoroutine(FadeOutAndLoadNextScene());
        }
    }

    IEnumerator FadeInTexts()
    {
        for (int i = 0; i < textsToFade.Length; i++)
        {
            yield return new WaitForSeconds(fadeInDelays[i]);
            StartCoroutine(Fade(textsToFade[i], 0f, 1f));
        }
    }

    IEnumerator FadeOutAndLoadNextScene()
    {
        isFadingOut = true;
        for (int i = 0; i < textsToFade.Length; i++)
        {
            StartCoroutine(Fade(textsToFade[i], 1f, 0f));
        }

        yield return new WaitForSeconds(fadeDuration); // Wait for fade out to finish
        SceneManager.LoadScene(nextSceneName);
    }

    IEnumerator Fade(TMP_Text text, float startAlpha, float endAlpha)
    {
        float elapsedTime = 0f;
        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            text.alpha = Mathf.Lerp(startAlpha, endAlpha, elapsedTime / fadeDuration);
            yield return null;
        }
        text.alpha = endAlpha; // Ensure final alpha is set correctly
    }
}