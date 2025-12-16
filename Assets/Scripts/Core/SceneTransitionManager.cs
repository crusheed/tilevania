using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneTransitionManager : MonoBehaviour
{
    public static SceneTransitionManager Instance;

    [SerializeField] private Image fadeImage;
    [SerializeField] private float fadeDuration = 1f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        StartCoroutine(FadeIn());
    }

    // -------------------------------
    // Load by NAME
    // -------------------------------
    public void LoadScene(string sceneName)
    {
        StartCoroutine(FadeAndSwitchScenes(sceneName, -1));
    }

    // -------------------------------
    // Load by INDEX
    // -------------------------------
    public void LoadScene(int sceneIndex)
    {
        StartCoroutine(FadeAndSwitchScenes(null, sceneIndex));
    }

    // -------------------------------
    // Shared coroutine for both
    // -------------------------------
    private IEnumerator FadeAndSwitchScenes(string sceneName, int sceneIndex)
    {
        yield return StartCoroutine(FadeOut());

        if (!string.IsNullOrEmpty(sceneName))
            yield return SceneManager.LoadSceneAsync(sceneName);
        else
            yield return SceneManager.LoadSceneAsync(sceneIndex);

        yield return StartCoroutine(FadeIn());
    }

    private IEnumerator FadeOut()
    {
        float t = 0f;
        Color c = fadeImage.color;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            c.a = Mathf.Lerp(0f, 1f, t / fadeDuration);
            fadeImage.color = c;
            yield return null;
        }
    }

    private IEnumerator FadeIn()
    {
        float t = 0f;
        Color c = fadeImage.color;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            c.a = Mathf.Lerp(1f, 0f, t / fadeDuration);
            fadeImage.color = c;
            yield return null;
        }
    }
}
