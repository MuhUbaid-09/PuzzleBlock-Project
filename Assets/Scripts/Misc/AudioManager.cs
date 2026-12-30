using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    public AudioSource sfxSource;
    public AudioSource musicSource;

    [Header("Music")]
    public AudioClip bgmClip;

    [Header("Gameplay SFX")]
    public AudioClip pickupClip;
    public AudioClip placeClip;
    public AudioClip invalidDropClip;
    public AudioClip lineClearClip;
    public AudioClip bonusClip;

    [Header("UI & End Game SFX")]
    public AudioClip buttonClickClip;
    public AudioClip newBestScoreClip;
    public AudioClip gameOverClip;

    public bool IsMuted { get; private set; }
    private const string MuteKey = "audio_muted";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        IsMuted = PlayerPrefs.GetInt(MuteKey, 0) == 1;
        ApplyMuteState();
    }

    private void Start()
    {
        if (musicSource != null && bgmClip != null && !musicSource.isPlaying)
        {
            musicSource.clip = bgmClip;
            musicSource.loop = true;
            musicSource.Play();
        }
    }

    public void PlaySFX(AudioClip clip, float volume = 1f, float pitch = 1f)
    {
        if (IsMuted || clip == null || sfxSource == null) return;

        sfxSource.pitch = pitch;
        sfxSource.PlayOneShot(clip, volume);
        sfxSource.pitch = 1f;
    }

    // Adds slight pitch variation so repeated block drops feel natural
    public void PlaySFXRandomPitch(AudioClip clip, float volume = 1f, float minPitch = 0.92f, float maxPitch = 1.08f)
    {
        PlaySFX(clip, volume, Random.Range(minPitch, maxPitch));
    }

    public void ToggleMute()
    {
        IsMuted = !IsMuted;
        PlayerPrefs.SetInt(MuteKey, IsMuted ? 1 : 0);
        PlayerPrefs.Save();
        ApplyMuteState();
    }

    private void ApplyMuteState()
    {
        if (sfxSource != null) sfxSource.mute = IsMuted;
        if (musicSource != null) musicSource.mute = IsMuted;
    }
}