using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class OptionsUI : MonoBehaviour
{
    public Slider volSlider, sensXSlider, sensYSlider;
    public AudioManager audioManager;
    public CameraController cameraController;

    private void Update()
    {
        audioManager.masterGroup.audioMixer.SetFloat("MasterVolume", volSlider.value);
        cameraController.sensX = sensXSlider.value;
        cameraController.sensY = sensYSlider.value;
    }
}
