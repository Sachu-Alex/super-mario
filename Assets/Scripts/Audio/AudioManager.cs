using UnityEngine;
using System.Collections.Generic;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [System.Serializable]
    public class SoundEntry
    {
        public string      name;
        public AudioClip   clip;
        [Range(0f, 1f)]
        public float       volume = 1f;
        [Range(0.5f, 2f)]
        public float       pitch  = 1f;
        public bool        loop   = false;
    }

    [Header("SFX")]
    [SerializeField] private List<SoundEntry> sounds;

    [Header("Music")]
    [SerializeField] private List<SoundEntry> music;
    [SerializeField] private AudioSource      musicSource;

    private Dictionary<string, SoundEntry> soundDict;
    private Dictionary<string, SoundEntry> musicDict;

    // Pool of SFX sources
    [SerializeField] private int sfxSourceCount = 8;
    private AudioSource[] sfxSources;
    private int sfxIndex;

    private float masterVolume = 1f;
    private float sfxVolume    = 1f;
    private float musicVolume  = 0.7f;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        soundDict = new Dictionary<string, SoundEntry>();
        musicDict = new Dictionary<string, SoundEntry>();

        foreach (var s in sounds) soundDict[s.name] = s;
        foreach (var m in music)  musicDict[m.name]  = m;

        // Create SFX source pool
        sfxSources = new AudioSource[sfxSourceCount];
        for (int i = 0; i < sfxSourceCount; i++)
        {
            sfxSources[i] = gameObject.AddComponent<AudioSource>();
            sfxSources[i].playOnAwake = false;
        }

        // Load saved volumes
        if (SaveSystem.Instance != null)
        {
            var d = SaveSystem.Instance.Data;
            masterVolume = d.masterVolume;
            sfxVolume    = d.sfxVolume;
            musicVolume  = d.musicVolume;
            if (musicSource) musicSource.volume = masterVolume * musicVolume;
        }
    }

    public void PlaySound(string name)
    {
        if (!soundDict.TryGetValue(name, out var entry)) return;

        var source = sfxSources[sfxIndex % sfxSourceCount];
        sfxIndex++;

        source.clip   = entry.clip;
        source.volume = entry.volume * masterVolume * sfxVolume;
        source.pitch  = entry.pitch + Random.Range(-0.05f, 0.05f);
        source.loop   = false;
        source.Play();
    }

    public void PlayMusic(string name)
    {
        if (!musicDict.TryGetValue(name, out var entry)) return;
        if (musicSource == null) return;

        musicSource.clip   = entry.clip;
        musicSource.volume = entry.volume * masterVolume * musicVolume;
        musicSource.loop   = true;
        musicSource.Play();
    }

    public void StopMusic() => musicSource?.Stop();

    public void SetMasterVolume(float value)
    {
        masterVolume = value;
        if (musicSource) musicSource.volume = masterVolume * musicVolume;
    }

    public void SetMusicVolume(float value)
    {
        musicVolume = value;
        if (musicSource) musicSource.volume = masterVolume * musicVolume;
    }

    public void SetSFXVolume(float value) => sfxVolume = value;
}
