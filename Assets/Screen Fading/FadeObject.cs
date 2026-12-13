using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FadeObject : MonoBehaviour
{
    private CanvasGroup fader;
    private Image image;
    private bool shouldDestroyOnComplete = true;
    private float fadeDuration = 0.0f;

    void Awake()
    {
        fader = GetComponent<CanvasGroup>();
        image = GetComponent<Image>();
        fadeDuration = FindAnyObjectByType<ScreenFadeManager>().defaultFadeDuration;
    }

    /// <summary>
    /// Set the color of the screen fade.
    /// </summary>
    /// <param name="color">The color to set the screen fade to.</param>
    public void SetFadeColor(Color color)
    {
        image.color = color;
    }

    /// <summary>
    /// Set the color of the screen fade.
    /// </summary>
    /// <param name="r">The red value of the new screen fade color.</param>
    /// <param name="g">The green value of the new screen fade color.</param>
    /// <param name="b">The blue value of the new screen fade color.</param>
    /// <param name="a">The alpha/opacity value of the new screen fade color.</param>
    public void SetFadeColor(float r, float g, float b, float a)
    {
        image.color = new Color(r, g, b, a);
    }


    /// <summary>
    /// Set whether the fade object should be destroyed when the fade is complete.
    /// </summary>
    /// <param name="destroyOnComplete">Whether to destroy the object when the fade is complete.</param>
    public void SetDestroyOnComplete(bool destroyOnComplete)
    {
        shouldDestroyOnComplete = destroyOnComplete;
    }

    /// <summary>
    /// Set the time over which the fade object should fade from the start opacity to the end opacity..
    /// </summary>
    /// <param name="fadeDuration">The time over which to fade from the start opacity to the end opacity.</param>
    public void SetFadeDuration(float fadeDuration)
    {
        this.fadeDuration = fadeDuration;
    }


    /// <summary>
    /// Start fading the Fade Object, lerping the opacity from the start opacting to the end opacity over the selected duration.
    /// </summary>
    /// <param name="startOpacity">The opacity to start the fading at.</param>
    /// <param name="endOpacity">The opacity to end the fading at.</param>
    /// <param name="fadeDuration">The time over which to fade from the start opacity to the end opacity.</param>
    public void startFade(float startOpacity, float endOpacity)
    {
        StartCoroutine(Fade(startOpacity, endOpacity, fadeDuration));
    }

    private IEnumerator Fade(float startOpacity, float endOpacity, float fadeDuration)
    {
        float elapsedTime = 0.0f;
        fader.alpha = startOpacity;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            fader.alpha = Mathf.Lerp(startOpacity, endOpacity, elapsedTime / fadeDuration);
            yield return null;
        }
        fader.alpha = endOpacity;
        
        if (shouldDestroyOnComplete)
        {
            Destroy(gameObject);
        }
    }
}