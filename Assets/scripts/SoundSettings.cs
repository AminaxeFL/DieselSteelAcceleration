using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SoundSettings : MonoBehaviour
{
    [SerializeField] private AudioMixer _masterMixer;
    [SerializeField] private GameObject _settingsPanel;
    [SerializeField] private Slider _musicSlider;
    [SerializeField] private Slider _sfxSlider;

    private const string MUSIC_KEY = "MusicVolume";
    private const string SFX_KEY = "SFXVolume";

    private void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            SettingsPanelActive();
        }
    }

    void Start()
    {
        float music = PlayerPrefs.GetFloat(MUSIC_KEY, 0.7f);
        float sfx = PlayerPrefs.GetFloat(SFX_KEY, 0.9f);

        _musicSlider.value = music;
        _sfxSlider.value = sfx;
        ApplyVolume(music, sfx);
    }


    public void SetMusicVolume(float value)
    {
        float safeValue = Mathf.Max(value, 0.0001f);
        PlayerPrefs.SetFloat(MUSIC_KEY, value);
        _masterMixer.SetFloat("MusicVol", Mathf.Log10(safeValue) * 20);
    }

    public void SetSFXVolume(float value)
    {
        float safeValue = Mathf.Max(value, 0.0001f);
        PlayerPrefs.SetFloat(SFX_KEY, value);
        _masterMixer.SetFloat("SFXVol", Mathf.Log10(safeValue) * 20);
    }

    private void ApplyVolume(float music, float sfx)
    {
        SetMusicVolume(music);
        SetSFXVolume(sfx);
    }

    public void SettingsPanelActive()
    {
        _settingsPanel.SetActive(!_settingsPanel.activeSelf);
    }
}