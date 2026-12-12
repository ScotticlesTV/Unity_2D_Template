using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    /// <summary>
    /// Public method to load a scene by its index after checking if a fade out should occur and executing it if true.
    /// </summary>
    /// <param name="sceneIndex">The index of the scene to load.</param>
    public void LoadSceneByIndex(int sceneIndex)
    {
        ScreenFadeManager sfm = FindAnyObjectByType<ScreenFadeManager>();

        if (sfm.shouldFadeOnExit && sfm != null)
        {
            sfm.FadeOut(sfm.exitFadeDuration, false);
            StartCoroutine(DelayLoadSceneByIndex(sfm.exitFadeDuration, sceneIndex));
        }
        else
        {
            SceneManager.LoadScene(sceneIndex);
        }
    }

    /// <summary>
    /// Load a scene by its index after a specified delay duration.
    /// </summary>
    /// <param name="delayDuration">The duration of the delay.</param>
    /// <param name="sceneIndex">The index of the scene to load.</param>
    private IEnumerator DelayLoadSceneByIndex(float delayDuration, int sceneIndex)
    {
        yield return new WaitForSeconds(delayDuration);
        SceneManager.LoadScene(sceneIndex);
    }

    /// <summary>
    /// Public method to exit the game after checking if a fade out should occur and executing it if true.
    /// </summary>
    public void QuitGame()
    {
        ScreenFadeManager sfm = FindAnyObjectByType<ScreenFadeManager>();

        if (sfm.shouldFadeOnExit && sfm != null)
        {
            float delayDuration = 2.0f;
            sfm.FadeOut(delayDuration, false);
            StartCoroutine(DelayQuitGame(delayDuration));
        }
        else
        {
            Application.Quit();
        }
    }

    /// <summary>
    /// Quit the game after a specified delay duration.
    /// </summary>
    /// <param name="delayDuration">The duration of the delay.</param>
    private IEnumerator DelayQuitGame(float delayDuration)
    {
        yield return new WaitForSeconds(delayDuration);
        Application.Quit();
    }
}
