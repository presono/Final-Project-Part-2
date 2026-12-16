using System;
using UnityEngine;

[CreateAssetMenu(fileName = "NewAudioEvent", menuName = "Modular Assets/AudioEvent")]
public class AudioEvent : ScriptableObject
{
    public event Action<AudioClip, Vector3, float, float> Raised;

    // broadcast clip
    public void Raise(AudioClip clip, Vector3 position, float volume = 1f, float pitch = 1f)
    {
        Raised?.Invoke(clip, position, volume, pitch);
    }
}