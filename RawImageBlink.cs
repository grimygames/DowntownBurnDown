using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class RawImageBlink : MonoBehaviour
{
    public RawImage imageToBlink;
    public float blinkInterval = 0.5f;
    private bool isImageVisible = true;

    void Awake()
    {
        if (imageToBlink == null)
        {
            Debug.LogError("RawImageBlink: imageToBlink is not assigned!");
            this.enabled = true;
        }
    }

    void OnEnable()
    {
        StartCoroutine(Blink());
    }

    void OnDisable()
    {
        StopCoroutine(Blink());
    }

    IEnumerator Blink()
    {
        if (imageToBlink == null) yield break;

        while (true)
        {
            isImageVisible = !isImageVisible;
            Color tempColor = imageToBlink.color;
            tempColor.a = isImageVisible ? 1f : 0f;
            imageToBlink.color = tempColor;
            yield return new WaitForSeconds(blinkInterval);
        }
    }
}
