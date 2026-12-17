using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;

public class ButtonHoverFade : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler
{
    public CanvasGroup highlight;
    public float fadeDuration = 0.25f;

    [Header("Hover Sound")]
    public AudioSource audioSource;
    public AudioClip hoverSound;

    private Coroutine fadeCoroutine;

    void Start()
    {
        highlight.alpha = 0f;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        FadeTo(1f);

        if (audioSource != null && hoverSound != null)
        {
            audioSource.PlayOneShot(hoverSound);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        FadeTo(0f);
    }

    void FadeTo(float target)
    {
        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        fadeCoroutine = StartCoroutine(Fade(target));
    }

    IEnumerator Fade(float target)
    {
        float start = highlight.alpha;
        float time = 0f;

        while (time < fadeDuration)
        {
            time += Time.deltaTime;

            highlight.alpha = Mathf.Lerp(
                start,
                target,
                time / fadeDuration
            );

            yield return null;
        }

        highlight.alpha = target;
    }
}