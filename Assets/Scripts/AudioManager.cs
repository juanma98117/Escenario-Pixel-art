using UnityEngine;
using UnityEngine.SceneManagement;

public enum Sound { Jump, Gem, Hurt, Victory, GameOver, Click, Pause }

// One persistent object for music and sound effects. Every scene has one so it
// can be played on its own; the copy from the previous scene wins.
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Music")]
    public AudioClip music;
    [Range(0f, 1f)] public float musicVolume = 0.35f;

    [Header("Sound effects")]
    public AudioClip jump;
    public AudioClip gem;
    public AudioClip hurt;
    public AudioClip victory;
    public AudioClip gameOver;
    public AudioClip click;
    public AudioClip pause;
    [Range(0f, 1f)] public float sfxVolume = 0.7f;

    AudioSource musicSource, sfxSource;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.clip = music;
        musicSource.loop = true;
        musicSource.playOnAwake = false;
        musicSource.volume = musicVolume;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;

        if (music != null) musicSource.Play();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        if (Instance == this) SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // Back to normal music after a victory, game over or pause
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SetMusicMuffled(false);
        if (music != null && !musicSource.isPlaying) musicSource.Play();
    }

    public static void Play(Sound sound)
    {
        if (Instance == null) return;
        AudioClip clip = Instance.ClipFor(sound);
        if (clip != null) Instance.sfxSource.PlayOneShot(clip, Instance.sfxVolume);
    }

    public void SetMusicMuffled(bool muffled)
    {
        musicSource.volume = muffled ? musicVolume * 0.3f : musicVolume;
    }

    public void StopMusic() { musicSource.Stop(); }

    AudioClip ClipFor(Sound sound)
    {
        switch (sound)
        {
            case Sound.Jump: return jump;
            case Sound.Gem: return gem;
            case Sound.Hurt: return hurt;
            case Sound.Victory: return victory;
            case Sound.GameOver: return gameOver;
            case Sound.Click: return click;
            default: return pause;
        }
    }
}
