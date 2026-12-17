
using UnityEngine;
using System.Collections;

public class CharacterFadeIn : MonoBehaviour
{
    public CanvasGroup characterGroup;

    [Header("Fade Settings")]
    public float fadeDuration = 2.5f;
    public float startDelay = 0.5f;

    void Start()
    {
        characterGroup.alpha = 0f;

        StartCoroutine(FadeIn());
    }

    IEnumerator FadeIn()
    {
        yield return new WaitForSeconds(startDelay);

        float time = 0f;

        while (time < fadeDuration)
        {
            time += Time.deltaTime;

            characterGroup.alpha =
                Mathf.Lerp(0f, 1f, time / fadeDuration);

            yield return null;
        }

        characterGroup.alpha = 1f;
    }
}
