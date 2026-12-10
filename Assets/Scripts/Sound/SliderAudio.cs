using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SliderAudio : MonoBehaviour
{
   [SerializeField] private AudioMixer audioMixer;
   [SerializeField] private string typeOfSound;
   [SerializeField] private Slider slider;
   private float multiplier = 25;

    public void SetUpSlider()
    {
        slider.onValueChanged.AddListener(ChangedValueFromSlider);
        slider.minValue = 0.0001f;
        slider.value = PlayerPrefs.GetFloat(typeOfSound, slider.value);
    }

    private void OnDisable()
    {
        PlayerPrefs.SetFloat(typeOfSound,slider.value);
    }
    private void ChangedValueFromSlider(float value)
    {
        audioMixer.SetFloat(typeOfSound,MathF.Log10(value) * multiplier);
    }
}
