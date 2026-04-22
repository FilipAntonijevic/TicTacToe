using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Clips")]
    public AudioClip musicClip;
    public AudioClip clickClip;
    public AudioClip placeClip;
    public AudioClip winClip;
    public AudioClip popupClip;

    private AudioSource musicSource;
    private AudioSource sfxSource;

    public bool MusicEnabled
    {
        get => PlayerPrefs.GetInt("music", 1) == 1;
        set { PlayerPrefs.SetInt("music", value ? 1 : 0); ApplyMusic(); }
    }

    public bool SfxEnabled
    {
        get => PlayerPrefs.GetInt("sfx", 1) == 1;
        set { PlayerPrefs.SetInt("sfx", value ? 1 : 0); }
    }

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.volume = 0.5f;
        sfxSource = gameObject.AddComponent<AudioSource>();

        if (musicClip) musicSource.clip = musicClip;
        ApplyMusic();
    }

    private void ApplyMusic()
    {
        if (MusicEnabled) { if (!musicSource.isPlaying) musicSource.Play(); }
        else musicSource.Stop();
    }

    public void PlayClick()  => PlaySFX(clickClip);
    public void PlayPlace()  => PlaySFX(placeClip);
    public void PlayWin()    => PlaySFX(winClip);
    public void PlayPopup()  => PlaySFX(popupClip);

    private void PlaySFX(AudioClip clip)
    {
        if (SfxEnabled && clip) sfxSource.PlayOneShot(clip);
    }
}
