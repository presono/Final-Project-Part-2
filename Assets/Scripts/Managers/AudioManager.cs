using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    // events
    [SerializeField] private AudioEvent audioEvent;
    [SerializeField] private AudioMixerGroup sfxMixerGroup;
    [SerializeField] private AudioMixerGroup musicMixerGroup;

    // bg
    [SerializeField] private AudioClip backgroundMusic;

    // pool 
    [SerializeField] private int poolSize = 12;
    [SerializeField] private float pitchVariance = 0.08f;

    private readonly Queue<AudioSource> sourcePool = new();
    private AudioSource musicSource;

    // build routed sfx and music source
    private void Awake()
    {
        for (int i = 0; i < poolSize; i++)
        {
            var go = new GameObject($"PooledSFXSource_{i}");
            go.transform.SetParent(transform);
            var source = go.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.outputAudioMixerGroup = sfxMixerGroup;
            sourcePool.Enqueue(source);
        }

        var musicGo = new GameObject("MusicSource");
        musicGo.transform.SetParent(transform);
        musicSource = musicGo.AddComponent<AudioSource>();
        musicSource.outputAudioMixerGroup = musicMixerGroup;
        musicSource.loop = true;

        if (backgroundMusic != null)
        {
            musicSource.clip = backgroundMusic;
            musicSource.Play();
        }
    }

    // subscribe to audio event
    private void OnEnable()
    {
        if (audioEvent != null)
            audioEvent.Raised += PlayClip;
    }

    // unsub from audio event
    private void OnDisable()
    {
        if (audioEvent != null)
            audioEvent.Raised -= PlayClip;
    }

    // play sfx through pooled source
    public void PlayClip(AudioClip clip, Vector3 position, float volume = 1f, float basePitch = 1f)
    {
        if (clip == null || sourcePool.Count == 0) return;

        AudioSource source = sourcePool.Dequeue();
        sourcePool.Enqueue(source);

        source.transform.position = position;
        source.spatialBlend = 0.5f;
        source.volume = volume;
        source.pitch = basePitch + Random.Range(-pitchVariance, pitchVariance);
        source.clip = clip;
        source.Play();
    }
}