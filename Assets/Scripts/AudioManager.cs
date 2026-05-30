using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public AudioMixerGroup masterGroup;

    void Start()
    {
        InvokeRepeating(nameof(RouteAudio), 0f, 1f);
    }

    void RouteAudio()
    {
        foreach (AudioSource source in FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
        {
            source.outputAudioMixerGroup = masterGroup;
        }
    }
}
