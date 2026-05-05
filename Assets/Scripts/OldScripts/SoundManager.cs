using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;
    public AudioSource musicSource;
    public AudioSource sfxSource;
    public AudioClip buttonClickSound;
    public AudioClip dragSound;
    public AudioClip dropSound;
    public AudioClip backgroundMusic;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        if (backgroundMusic != null && musicSource != null)
        {
            musicSource.clip = backgroundMusic;
            musicSource.loop = true;
            musicSource.Play();
        }
    }

    public void PlayButtonClick()
    {
        if (buttonClickSound != null && sfxSource != null)
            sfxSource.PlayOneShot(buttonClickSound);
    }

    public void PlayDragSound()
    {
        if (dragSound != null && sfxSource != null)
            sfxSource.PlayOneShot(dragSound);
    }

    public void PlayDropSound()
    {
        if (dropSound != null && sfxSource != null)
            sfxSource.PlayOneShot(dropSound);
    }
}
