using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public AudioMixerGroup masterGroup;
    public AudioMixerGroup sfxGroup;

    void Start()
    {
        InvokeRepeating(nameof(RouteAudio), 0f, 1f);
        sfxGroup.audioMixer.SetFloat("MasterVolume", FindFirstObjectByType<OptionsUI>(FindObjectsInactive.Include).volSlider.value);
    }

    void RouteAudio()
    {
        foreach (AudioSource source in FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
        {
            if (source.outputAudioMixerGroup == null)
                source.outputAudioMixerGroup = sfxGroup;
        }
    }
}
