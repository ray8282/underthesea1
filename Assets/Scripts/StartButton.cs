using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class StartButton : MonoBehaviour
{
    [Header("Scene Settings")]
    public string sceneName = "GameScene";

    [Header("Click Sound")]
    public AudioSource audioSource;
    public AudioClip clickSound;

    private bool isLoading = false;

    public void StartGame()
    {
        if (isLoading)
            return;

        isLoading = true;

        StartCoroutine(LoadGameScene());
    }

    IEnumerator LoadGameScene()
    {
        // 클릭 효과음 재생
        if (audioSource != null && clickSound != null)
        {
            audioSource.PlayOneShot(clickSound);

            // 효과음이 끝날 때까지 대기
            yield return new WaitForSeconds(clickSound.length);
        }

        // 게임 씬으로 이동
        SceneManager.LoadScene(sceneName);
    }
}