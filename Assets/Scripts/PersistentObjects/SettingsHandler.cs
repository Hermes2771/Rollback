using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

[Serializable]
public class Settings
{
    public bool animations;
    public float sfx_volume;
    public float music_volume;

    public Settings(bool animations, float sfx_volume, float music_volume)
    {
        this.animations = animations;
        this.sfx_volume = sfx_volume;
        this.music_volume = music_volume;
    }
}

public class SettingsHandler : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject main_panel;
    public Settings settings;
    static SettingsHandler instance;
    bool is_open;

    [Header("Component References")]
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private Button anim_bttn; // Controls whether animations will play
    [SerializeField] private Button vfx_bttn; // Controls whether VFX / Post Processing is enabled
    [SerializeField] private Slider sfx_slider; // Controls the sound effects volume
    [SerializeField] private Slider music_slider; // Controls the music volume

    void Start()
    {
        DDOL();
        LoadDefaults();
        ChangeButtonIcon(settings.animations, anim_bttn);

        sfx_slider.onValueChanged.AddListener(delegate {UpdateVolume("SFXVolume", sfx_slider.value); });
        music_slider.onValueChanged.AddListener(delegate {UpdateVolume("MusicVolume", music_slider.value); });

        UpdateVolume("SFXVolume", sfx_slider.value);
        UpdateVolume("MusicVolume", music_slider.value);
    }

    void DDOL()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    void UpdateVolume(string volume_name, float new_value)
    {
        mixer.SetFloat(volume_name, new_value);
    }

    void LoadDefaults()
    {
        settings.animations = true;
        settings.sfx_volume = 100f;
        settings.music_volume = 100f;
    }

    public void FlipStatus()
    {
        is_open = !is_open;
        OpenSettings(is_open);
    }

    void OpenSettings(bool status)
    {
        main_panel.SetActive(status);
        is_open = status;
    }

    public void FlipAnimations()
    {
        settings.animations = !settings.animations;
        ChangeButtonIcon(settings.animations, anim_bttn);
    }

    void ChangeButtonIcon(bool active, Button bttn)
    {
        bttn.image.color = (active) ? Color.green : Color.red;
    }
}
