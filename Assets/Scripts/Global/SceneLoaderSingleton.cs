using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoaderSingleton : MonoBehaviour
{
    public static SceneLoaderSingleton Instance { private set; get; }

    [SerializeField] float fadeDuration = 0.5f;
    [SerializeField] CanvasGroup loadingCanvas;
    [SerializeField] float loadDelay = 0.5f;

    bool isLoading;
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(this);
    }

    public void LoadScene(int sceneIndex)
    {
        if (!isLoading)
        {
            StartCoroutine(LoadSequence(sceneIndex));
        } 
    }

    public void RestartLevel()
    {
        int activeSceneIndex = SceneManager.GetActiveScene().buildIndex;

        LoadScene(activeSceneIndex);
    }

    IEnumerator LoadSequence(int sceneIndex)
    {
        isLoading = true;
        loadingCanvas.blocksRaycasts = true;

        yield return new WaitForSecondsRealtime(loadDelay); // let the click audio play, lol

        yield return FadeCoroutine(1f);
        yield return SceneManager.LoadSceneAsync(sceneIndex);
        yield return FadeCoroutine(0f);

        loadingCanvas.blocksRaycasts = false;
        isLoading = false;

        GameManagerSingleton.Instance.ResetCanvasStates();
    }

    IEnumerator FadeCoroutine(float imageAlpha)
    {
        float start = loadingCanvas.alpha;

        for (float t = 0f; t < fadeDuration; t += Mathf.Min(Time.unscaledDeltaTime, 1f / 30f))
        {
            loadingCanvas.alpha = Mathf.Lerp(start, imageAlpha, t / fadeDuration);
            yield return null;
        }

        loadingCanvas.alpha = imageAlpha;
    }
}
