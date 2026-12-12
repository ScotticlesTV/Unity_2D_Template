using UnityEngine;

public class ScreenFadeManager : MonoBehaviour
{
    [Header("Fade Config")]
    [Tooltip("The default color the screen should fade with unless otherwise set.")]
    public Color defaultFadeColor = new Color(0, 0, 0, 1);
    [Tooltip("Whether the screen should fade on entering the level.")]
    public bool shouldFadeOnStart = false;
    [Tooltip("How long the screen fade should take on the level start.")]
    public float startFadeDuration = 1.0f;


    [Tooltip("Whether the screen should fade on exiting the level.")]
    public bool shouldFadeOnExit = false;
    [Tooltip("How long the screen fade should take on exiting the level.")]
    public float exitFadeDuration = 1.0f;

    [Header("Fade Object")]
    [Tooltip("The fading object Prefab.")]
    [SerializeField] GameObject fadeObject;
    private Canvas canvas;

    void Awake()
    {
        canvas = gameObject.GetComponent<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("Canvas component could not be found: ScreenFadeManager must be attached to a Canvas.");
        }
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (shouldFadeOnStart)
        {
            FadeObject fadingObject = Instantiate(fadeObject, canvas.transform).GetComponent<FadeObject>();
            fadingObject.SetFadeColor(defaultFadeColor);
            fadingObject.startFade(1, 0, startFadeDuration);
        }
    }

    /// <summary>
    /// Public method to fade the screen out over the specified duration.
    /// </summary>
    /// <param name="fadeDuration">The time over which to fade the screen.</param>
    public void FadeIn(float fadeDuration)
    {
        FadeObject fadingObject = Instantiate(fadeObject, canvas.transform).GetComponent<FadeObject>();
        fadingObject.SetFadeColor(defaultFadeColor);
        fadingObject.startFade(1, 0, fadeDuration); 
    }

    /// <summary>
    /// Public method to fade the screen in over the specified duration.
    /// </summary>
    /// <param name="fadeDuration">The time over which to fade the screen.</param>
    public void FadeOut(float fadeDuration)
    {
        FadeObject fadingObject = Instantiate(fadeObject, canvas.transform).GetComponent<FadeObject>();
        fadingObject.SetFadeColor(defaultFadeColor);
        fadingObject.startFade(0, 1, fadeDuration);
    }

    /// <summary>
    /// Public method to fade the screen in over the specified duration and set whether the fade object should be destroyed when the fade is complete.
    /// </summary>
    /// <param name="fadeDuration">The time over which to fade the screen.</param
    /// <param name="shouldDestroyOnComplete">Whether to destroy the fade object when the fade is complete.</param>
    public void FadeOut(float fadeDuration, bool shouldDestroyOnComplete)
    {
        FadeObject fadingObject = Instantiate(fadeObject, canvas.transform).GetComponent<FadeObject>();
        fadingObject.SetFadeColor(defaultFadeColor);
        fadingObject.SetDestroyOnComplete(shouldDestroyOnComplete);
        fadingObject.startFade(0, 1, fadeDuration);
    }
}