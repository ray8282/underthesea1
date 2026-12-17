using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneFade : MonoBehaviour
{
    public static SceneFade Instance;

    public Image fadeImage;
    public float fadeDuration = 1.5f;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // 처음에는 검은 화면
        SetAlpha(1f);
    }

    void Start()
    {
        // 씬 시작 시 서서히 밝아짐
        StartCoroutine(FadeIn());
    }

    void SetAlpha(float alpha)
    {
        Color color = fadeImage.color;
        color.a = alpha;
        fadeImage.color = color;
    }

    IEnumerator FadeIn()
    {
        fadeImage.raycastTarget = true;

        float time = 0f;

        while (time < fadeDuration)
        {
            time += Time.unscaledDeltaTime;
            SetAlpha(1f - Mathf.Clamp01(time / fadeDuration));
            yield return null;
        }

        SetAlpha(0f);
        fadeImage.raycastTarget = false;
    }

    IEnumerator FadeOutAndLoad(string sceneName)
    {
        fadeImage.raycastTarget = true;

        float time = 0f;

        while (time < fadeDuration)
        {
            time += Time.unscaledDeltaTime;
            SetAlpha(Mathf.Clamp01(time / fadeDuration));
            yield return null;
        }

        SetAlpha(1f);

        SceneManager.LoadScene(sceneName);

        // 다음 씬이 로드된 뒤 밝아짐
        yield return FadeIn();
    }

    public static void LoadSceneWithFade(string sceneName)
    {
        if (Instance != null)
        {
            Instance.StartCoroutine(
                Instance.FadeOutAndLoad(sceneName)
            );
        }
        else
        {
            SceneManager.LoadScene(sceneName);
        }
    }
}
