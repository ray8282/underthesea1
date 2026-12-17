using UnityEngine;
using System.Collections;

public class QuitButton : MonoBehaviour
{
    [Header("Click Sound")]
    public AudioSource audioSource;
    public AudioClip clickSound;

    private bool isQuitting = false;

    public void QuitGame()
    {
        if (isQuitting)
            return;

        isQuitting = true;

        StartCoroutine(QuitAfterSound());
    }

    IEnumerator QuitAfterSound()
    {
        if (audioSource != null && clickSound != null)
        {
            audioSource.PlayOneShot(clickSound);

            yield return new WaitForSeconds(clickSound.length);
        }

        // 게임 종료
        Application.Quit();

        // Unity 에디터 테스트용
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}