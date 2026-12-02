using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SoundSettings : MonoBehaviour
{
    public AudioMixer masterMixer;

    public Slider masterSlider;
    public Slider musicSlider;
    public Slider sfxSlider;
    
    private const string MASTER_KEY = "MasterVolume";
    private const string MUSIC_KEY = "MusicVolume";
    private const string SFX_KEY = "SFXVolume";

    void Start()
    {
        float master = PlayerPrefs.GetFloat(MASTER_KEY, 0.8f);
        float music = PlayerPrefs.GetFloat(MUSIC_KEY, 0.7f);
        float sfx = PlayerPrefs.GetFloat(SFX_KEY, 0.9f);

        masterSlider.value = master;
        musicSlider.value = music;
        sfxSlider.value = sfx;

        ApplyVolume(master, music, sfx);
    }
    public void SetMasterVolume(float value)
    {
        PlayerPrefs.SetFloat(MASTER_KEY, value);
        masterMixer.SetFloat("MasterVol", Mathf.Log10(value) * 20);
    }


    public void SetMusicVolume(float value)
    {
        PlayerPrefs.SetFloat(MUSIC_KEY, value);
        masterMixer.SetFloat("MusicVol", Mathf.Log10(value) * 20);
    }

    public void SetSFXVolume(float value)
    {
        PlayerPrefs.SetFloat(SFX_KEY, value);
        masterMixer.SetFloat("SFXVol", Mathf.Log10(value) * 20);
    }

    private void ApplyVolume(float master, float music, float sfx)
    {
        masterMixer.SetFloat("MasterVol", Mathf.Log10(master) * 20);
        masterMixer.SetFloat("MusicVol", Mathf.Log10(music) * 20);
        masterMixer.SetFloat("SFXVol", Mathf.Log10(sfx) * 20);
    }

    // Кнопка Mute
    public void ToggleMute(bool isMuted)
    {
        if (isMuted)
            masterMixer.SetFloat("MasterVol", -80f);
        else
            SetMasterVolume(masterSlider.value);
    }

    public void SetVolume(float volume)
    {
        AudioListener.volume = volume;
        PlayerPrefs.SetFloat("Volume", volume);
    }
}