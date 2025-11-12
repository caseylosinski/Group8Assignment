using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(AudioSource))]
public class MusicPlayer : MonoBehaviour
{
    public static MusicPlayer Instance { get; private set; }

    [Header("Default Music")]
    [Tooltip("Played on the very first scene if set.")]
    public AudioClip defaultMusic;
    [Range(0f, 1f)] public float startVolume = 0.6f;
    public bool playOnStart = true;
    public bool loop = true;

    [Header("Per-Scene Tracks (optional)")]
    public SceneTrack[] sceneTracks;   // map scene names -> clips
    [System.Serializable]
    public struct SceneTrack
    {
        public string sceneName;
        public AudioClip clip;
    }

    AudioSource _source;
    Coroutine _xFade;

    void Awake()
    {
        // Singleton that persists across scenes
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        _source = GetComponent<AudioSource>();
        _source.playOnAwake = false;
        _source.loop = loop;
        _source.volume = startVolume;

        if (playOnStart && defaultMusic != null)
            Play(defaultMusic);

        // Auto-swap music when scenes change (only if you filled sceneTracks)
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        if (Instance == this)
            SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (sceneTracks == null || sceneTracks.Length == 0) return;

        for (int i = 0; i < sceneTracks.Length; i++)
        {
            if (sceneTracks[i].sceneName == scene.name && sceneTracks[i].clip != null)
            {
                // Only change if different to avoid restarting same song
                if (_source.clip != sceneTracks[i].clip)
                    CrossfadeTo(sceneTracks[i].clip, 0.75f);
                return;
            }
        }
    }

    // -------- Public controls (call these from anywhere/UI) --------
    public void Play(AudioClip clip)
    {
        if (clip == null) return;
        _source.clip = clip;
        _source.loop = loop;
        _source.Play();
    }

    public void Stop() => _source.Stop();

    public void SetVolume(float v) => _source.volume = Mathf.Clamp01(v);

    public void Mute(bool on) => _source.mute = on;

    public void CrossfadeTo(AudioClip clip, float seconds = 1f)
    {
        if (clip == null) return;
        if (_xFade != null) StopCoroutine(_xFade);
        _xFade = StartCoroutine(CoCrossfade(clip, seconds));
    }

    IEnumerator CoCrossfade(AudioClip newClip, float seconds)
    {
        float t = 0f;
        float startVol = _source.volume;

        // fade out
        while (t < seconds)
        {
            t += Time.unscaledDeltaTime;
            _source.volume = Mathf.Lerp(startVol, 0f, t / seconds);
            yield return null;
        }

        // swap
        _source.clip = newClip;
        _source.loop = loop;
        _source.Play();

        // fade in
        t = 0f;
        while (t < seconds)
        {
            t += Time.unscaledDeltaTime;
            _source.volume = Mathf.Lerp(0f, startVol, t / seconds);
            yield return null;
        }

        _source.volume = startVol;
        _xFade = null;
    }
}
