using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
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
    [SerializeField] private LoadingScreenCore lsc;
    public Settings settings;
    static SettingsHandler instance;
    bool is_open;

    [Header("Component References")]
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private Slider sfx_slider; // Controls the sound effects volume
    [SerializeField] private Slider music_slider; // Controls the music volume

    void Start()
    {
        DDOL();
        LoadDefaults();

        sfx_slider.onValueChanged.AddListener(delegate {UpdateVolume("SFXVolume", sfx_slider.value); });
        music_slider.onValueChanged.AddListener(delegate {UpdateVolume("MusicVolume", music_slider.value); });

        UpdateVolume("SFXVolume", sfx_slider.value);
        UpdateVolume("MusicVolume", music_slider.value);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (main_panel.activeSelf)
            {
                CloseSettings();
            }
            else
            {
                OpenSettings();
            }
        }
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

    public void ToMainMenu()
    {
        try
        {
            lsc.LoadScene("IntroScene");
        }
        catch (Exception)
        {
            GameObject.FindAnyObjectByType<LoadingScreenCore>().LoadScene("IntroScene");
        }

        CloseSettings();
    }

    void UpdateVolume(string volume_name, float new_value)
    {
        mixer.SetFloat(volume_name, new_value);
    }

    void LoadDefaults()
    {
        settings.sfx_volume = 100f;
        settings.music_volume = 100f;
    }

    public void CloseSettings()
    {
        main_panel.SetActive(false);
    }

    public void OpenSettings()
    {
        main_panel.SetActive(true);
    }
}
