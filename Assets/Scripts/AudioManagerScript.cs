using UnityEngine;

public class AudioManagerScript : MonoBehaviour
{
    public static AudioManagerScript Instance; // static instance variale to ensure singleton 

    [Header("Music Settings")]
    private AudioSource musicSource;
    public AudioClip splashMusic;
    public AudioClip mainMenuMusic;
    public AudioClip gamePlayMusic;

    [Header("SFX Settings")]
    private AudioSource sfxSource;
    public AudioClip buttonClickSound; 

    void Awake()
    {
        // Singleton Initialization
        if (Instance == null)
        {
            Instance = this; // sets itself as Instance
            DontDestroyOnLoad(gameObject); // make object persisitent across scene
            InitializeAudioSources();
        }
        else
        {
            Destroy(gameObject); // destroys duplicate instance to maintain singleton pattern
        }
    }

    private void InitializeAudioSources()
    {
        // Music Source
        if (musicSource == null)
        {
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.playOnAwake = false;
        }
        // SFX Source
        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
        }
    }
    // Music Controls
    public void PlayMusic(AudioClip clip, bool loop = true)
    {
        if (musicSource.clip == clip && musicSource.isPlaying) // checks if the same clip is already playing, avoid restarting
            return;

        musicSource.clip = clip;
        musicSource.loop = loop;
        musicSource.Play();
    }

    public void StopMusic()
    {
        musicSource.Stop();

    }
    // SFX Controls
    public void PlaySFX(AudioClip clip)
    {
        if (clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
    public void PlayButtonClick()
    {
        PlaySFX(buttonClickSound);
    }
}