using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;
using System.Collections;

public class OptionsUI : MonoBehaviour
{
    public Slider volSlider, sensXSlider, sensYSlider;
    public AudioManager audioManager;
    public CameraController cameraController;
    public TMP_Dropdown dropdown;


    IEnumerator Start()
    {
        yield return LocalizationSettings.InitializationOperation;


        dropdown.ClearOptions();

        var locales = LocalizationSettings.AvailableLocales.Locales;

        foreach (var locale in locales)
            dropdown.options.Add(new TMP_Dropdown.OptionData(locale.LocaleName));

        int currentIndex = locales.IndexOf(LocalizationSettings.SelectedLocale);
        dropdown.value = currentIndex;
        dropdown.RefreshShownValue();

        dropdown.onValueChanged.AddListener(ChangeLanguage);
    }
    private void Awake()
    {
        audioManager = FindFirstObjectByType<AudioManager>();
        cameraController = FindFirstObjectByType<CameraController>();

    }

    void ChangeLanguage(int index)
    {
        LocalizationSettings.SelectedLocale =
            LocalizationSettings.AvailableLocales.Locales[index];
    }

    private void Update()
    {
        audioManager.sfxGroup.audioMixer.SetFloat("MasterVolume", volSlider.value);
        if(cameraController != null)
        {
            cameraController.sensX = sensXSlider.value;
            cameraController.sensY = sensYSlider.value;

        }
    }

    //public void Load()
    //{
    //    audioManager.sfxGroup.audioMixer.SetFloat("MasterVolume", volSlider.value);
    //    cameraController.sensX = sensXSlider.value;
    //    cameraController.sensY = sensYSlider.value;
    //}
}
