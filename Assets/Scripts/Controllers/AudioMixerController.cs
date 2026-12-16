using UnityEngine;
using UnityEngine.Audio;

public class AudioMixerController : MonoBehaviour
{
    [SerializeField] private AudioMixer mainMixer;

    // set master channel db level
    public void SetMasterVolume(float sliderValue)
    {
        SetChannelVolume("MasterVolume", sliderValue);
    }

    // set sfx channel db level
    public void SetSFXVolume(float sliderValue)
    {
        SetChannelVolume("SFXVolume", sliderValue);
    }

    // set music channel db level
    public void SetMusicVolume(float sliderValue)
    {
        SetChannelVolume("MusicVolume", sliderValue);
    }

    // convert linear slider logarithmic db level
    private void SetChannelVolume(string parameterName, float value)
    {
        if (mainMixer == null) return;
        float clamped = Mathf.Clamp(value, 0.0001f, 1f);
        mainMixer.SetFloat(parameterName, Mathf.Log10(clamped) * 20f);
    }
}