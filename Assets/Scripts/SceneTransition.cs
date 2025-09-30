using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.UI; // Needed for Image

public class SceneTranstion : MonoBehaviour
{
    [Header("Scene Settings")]
    [Tooltip("Name of the scene to load. Leave empty to load the next scene in build settings.")]
    public string sceneName;

    [Header("Fade Settings")]
    public Image fadeImage; // Drag the fullscreen black image here
    public float fadeDuration = 1.5f;
    public float delayBeforeLoad = 0.5f;

    private void Start()
    {
        if (fadeImage != null)
        {
            // Start scene fully black
            Color c = fadeImage.color;
            fadeImage.color = new Color(c.r, c.g, c.b, 1f);

            // Fade in
            StartCoroutine(FadeIn());
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            StartCoroutine(LoadSceneWithFade());
        }
    }

    private IEnumerator FadeIn()
    {
        float elapsed = 0f;
        Color c = fadeImage.color;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Clamp01(1f - (elapsed / fadeDuration));
            fadeImage.color = new Color(c.r, c.g, c.b, alpha);
            yield return null;
        }

        // Ensure fully transparent at the end
        fadeImage.color = new Color(c.r, c.g, c.b, 0f);
    }

    private IEnumerator LoadSceneWithFade()
    {
        float elapsed = 0f;
        Color c = fadeImage.color;

        // Fade out
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Clamp01(elapsed / fadeDuration);
            fadeImage.color = new Color(c.r, c.g, c.b, alpha);
            yield return null;
        }

        yield return new WaitForSeconds(delayBeforeLoad);

        // Load target scene
        if (!string.IsNullOrEmpty(sceneName))
        {
            if (Application.CanStreamedLevelBeLoaded(sceneName))
            {
                SceneManager.LoadScene(sceneName);
            }
            else
            {
                Debug.LogError($"Scene '{sceneName}' cannot be found. Please check the build settings.");
            }
        }
        else
        {
            int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
            int nextSceneIndex = currentSceneIndex + 1;

            if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
            {
                SceneManager.LoadScene(nextSceneIndex);
            }
            else
            {
                Debug.LogWarning("No more scenes in the build settings to load.");
            }
        }
    }
}