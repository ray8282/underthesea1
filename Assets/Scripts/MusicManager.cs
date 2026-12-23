using System.Collections;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    private AudioSource audioSource;
    private Coroutine fadeRoutine;

    [Header("Music Fade")]
    public float fadeDuration = 1.5f;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.loop = true;
        audioSource.playOnAwake = false;
    }

    public void StopMusic()
    {
        if (audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }

    public void PlayMusic(AudioClip newMusic)
    {
        if (newMusic == null)
            return;

        if (audioSource.clip == newMusic && audioSource.isPlaying)
            return;

        if (fadeRoutine != null)
            StopCoroutine(fadeRoutine);

        fadeRoutine = StartCoroutine(ChangeMusic(newMusic));
    }

    IEnumerator ChangeMusic(AudioClip newMusic)
    {
        // 기존 음악 페이드 아웃
        float startVolume = audioSource.volume;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            audioSource.volume = Mathf.Lerp(
                startVolume, 0f, elapsed / fadeDuration
            );
            yield return null;
        }

        audioSource.volume = 0f;
        audioSource.Stop();

        // 새 음악 재생
        audioSource.clip = newMusic;
        audioSource.Play();

        // 새 음악 페이드 인
        elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            audioSource.volume = Mathf.Lerp(
                0f, 1f, elapsed / fadeDuration
            );
            yield return null;
        }

        audioSource.volume = 1f;
        fadeRoutine = null;
    }
}