using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SoundMixerManager : MonoBehaviour
{
    [SerializeField] private AudioMixer _audioMixer;

    [Header("Sliders")]
    [SerializeField] private Slider _masterSlider;
    [SerializeField] private Slider _soundFXSlider;
    [SerializeField] private Slider _musicSlider;

    private const string MASTER = "MasterVolume";
    private const string SFX = "SoundFXVolume";
    private const string MUSIC = "MusicVolume";

    private void Start()
    {
        Init(_masterSlider, MASTER);
        Init(_soundFXSlider, SFX);
        Init(_musicSlider, MUSIC);
    }

    private void Init(Slider slider, string param)
    {
        float saved = PlayerPrefs.GetFloat(param, 1f);
        slider.SetValueWithoutNotify(saved);
        Apply(param, saved);
    }

    private void Apply(string param, float value)
    {
        value = Mathf.Max(value, 0.0001f);
        _audioMixer.SetFloat(param, Mathf.Log10(value) * 20f);
        PlayerPrefs.SetFloat(param, value);
    }

    public void SetMasterVolume(float value) => Apply(MASTER, value);
    public void SetSoundFXVolume(float value) => Apply(SFX, value);
    public void SetMusicVolume(float value) => Apply(MUSIC, value);
}