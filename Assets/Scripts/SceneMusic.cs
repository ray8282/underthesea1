using UnityEngine;

public class SceneMusic : MonoBehaviour
{
    public AudioClip backgroundMusic;

    void Start()
    {
        MusicManager musicManager = FindObjectOfType<MusicManager>();

        if (musicManager == null)
            return;

        if (backgroundMusic == null)
        {
            musicManager.StopMusic();
        }
        else
        {
            musicManager.PlayMusic(backgroundMusic);
        }
    }
}