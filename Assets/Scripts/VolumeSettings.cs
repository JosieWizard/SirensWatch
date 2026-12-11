using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSettings : MonoBehaviour
{
    public AudioMixer mainMixer;
    public Slider masterSlider;
    public TextMeshProUGUI masterText;
    private float currVolume;

    private const string VolumePrefKey = "MasterVolumePref";

    private void Start()
    {
        // Load saved volume or default to full volume (1.0)
        float savedVolume = PlayerPrefs.GetFloat(VolumePrefKey, 1f);
        masterSlider.value = savedVolume;
        SetMasterVolume(savedVolume);
    }

    public void SetMasterVolume(float sliderValue)
    {
        // Convert linear slider (0.0001 to 1) to logarithmic decibels (-80dB to 0dB)
        float decibels = Mathf.Log10(sliderValue) * 20f;
        mainMixer.SetFloat("MasterVolume", decibels);

        currVolume = Mathf.Round(sliderValue * 100);

        // Save setting for future sessions
        PlayerPrefs.SetFloat(VolumePrefKey, sliderValue);
    }

    private void Update()
    {
        masterText.SetText(currVolume.ToString());
    }
}